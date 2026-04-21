using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Threading.Tasks;

public static class ImageResizerParallel
{
    public static void Main(string[] args) => Run(args);
    static readonly Dictionary<string, (int W, int H)> Resolutions = new()
    {
        { "1080p", (1920, 1080) },
        { "720p",  (1280, 720)  },
        { "480p",  (854,  480)  },
    };

    public static void Run(string[] args)
    {
        var sw = Stopwatch.StartNew();

        string inputFolder = args != null && args.Length > 0 ? args[0] : @"C:\Users\kilia\Pictures\Exercice_C#\Model";
        string outputFolder = args != null && args.Length > 1 ? args[1] : @"C:\Users\kilia\Pictures\Exercice_C#\ResultatParallel";

        if (!Directory.Exists(inputFolder))
        {
            Console.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        Directory.CreateDirectory(outputFolder);

        var extensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".bmp" };

        var files = Directory.GetFiles(inputFolder)
                             .Where(f => extensions.Contains(Path.GetExtension(f)))
                             .ToArray();

        if (files.Length == 0)
        {
            Console.WriteLine("No images found in input folder.");
            return;
        }

        var formats = new (ImageFormat Format, string Ext)[]
        {
            (ImageFormat.Jpeg, ".jpg"),
            (ImageFormat.Png,  ".png"),
            (ImageFormat.Bmp,  ".bmp"),
        };

        var fileOptions = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount) };

        Parallel.ForEach(files, fileOptions, file =>
        {
            Console.WriteLine($"\n[Parallel] Processing: {Path.GetFileName(file)}");
            try
            {
                byte[] data = File.ReadAllBytes(file);

                var combos = Resolutions.SelectMany(res => formats.Select(fmt => (ResName: res.Key, Size: res.Value, Format: fmt.Format, Ext: fmt.Ext))).ToArray();

                var innerOptions = new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };

                Parallel.ForEach(combos, innerOptions, combo =>
                {
                    try
                    {
                        using var ms = new MemoryStream(data);
                        using var original = Image.FromStream(ms);

                        var (targetW, targetH) = combo.Size;
                        using var resized = ResizeImage(original, targetW, targetH);

                        string baseName = Path.GetFileNameWithoutExtension(file);
                        string outName = $"{baseName}_{combo.ResName}{combo.Ext}";
                        string outputPath = Path.Combine(outputFolder, outName);

                        if (combo.Format.Equals(ImageFormat.Jpeg))
                        {
                            var encoder = GetEncoder(ImageFormat.Jpeg);
                            var encoderParams = new EncoderParameters(1);
                            encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
                            resized.Save(outputPath, encoder, encoderParams);
                        }
                        else
                        {
                            resized.Save(outputPath, combo.Format);
                        }

                        Console.WriteLine($"  ✓ {combo.ResName} {combo.Ext} → {resized.Width}x{resized.Height} saved");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"  ✗ Error processing combo for file {Path.GetFileName(file)}: {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Error reading file {Path.GetFileName(file)}: {ex.Message}");
            }
        });

        sw.Stop();
        Console.WriteLine("\n[Parallel] Done!");
        Console.WriteLine($"[Parallel] Elapsed: {sw.ElapsedMilliseconds} ms");
    }

    static Bitmap ResizeImage(Image original, int targetW, int targetH)
    {
        float ratio = Math.Min((float)targetW / original.Width,
                               (float)targetH / original.Height);
        int newW = Math.Max(1, (int)(original.Width * ratio));
        int newH = Math.Max(1, (int)(original.Height * ratio));

        var resized = new Bitmap(newW, newH);
        resized.SetResolution(original.HorizontalResolution, original.VerticalResolution);

        using var graphics = Graphics.FromImage(resized);
        graphics.CompositingMode = CompositingMode.SourceCopy;
        graphics.CompositingQuality = CompositingQuality.HighQuality;
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.SmoothingMode = SmoothingMode.HighQuality;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

        using var wrapMode = new ImageAttributes();
        wrapMode.SetWrapMode(WrapMode.TileFlipXY);

        graphics.DrawImage(original, new Rectangle(0, 0, newW, newH), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, wrapMode);

        return resized;
    }

    static ImageCodecInfo GetEncoder(ImageFormat format)
    {
        return ImageCodecInfo.GetImageEncoders().FirstOrDefault(codec => codec.FormatID == format.Guid)
               ?? ImageCodecInfo.GetImageEncoders()[0];
    }
}
