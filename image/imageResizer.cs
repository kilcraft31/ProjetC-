using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class ImageResizer
{
    static readonly Dictionary<string, (int W, int H)> Resolutions = new()
    {
        { "1080p", (1920, 1080) },
        { "720p",  (1280, 720)  },
        { "480p",  (854,  480)  },
    };

    static void Main(string[] args)
    {
        var sw = Stopwatch.StartNew();
        string inputFolder = args.Length > 0 ? args[0] : @"C:\Users\kilia\Pictures\Exercice_C#\Model";
        string outputFolder = args.Length > 1 ? args[1] : @"C:\Users\kilia\Pictures\Exercice_C#\Resultat";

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

        foreach (var file in files)
        {
            Console.WriteLine($"\nProcessing: {Path.GetFileName(file)}");
            try
            {
                using var original = Image.FromFile(file);

                foreach (var kv in Resolutions)
                {
                    var resName = kv.Key;
                    var (targetW, targetH) = kv.Value;

                    using var resized = ResizeImage(original, targetW, targetH);

                    string outputPath = Path.Combine(outputFolder,
                        $"{Path.GetFileNameWithoutExtension(file)}_{resName}.jpg");

                    var encoder = GetEncoder(ImageFormat.Jpeg);
                    var encoderParams = new EncoderParameters(1);
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Quality, 90L);

                    resized.Save(outputPath, encoder, encoderParams);
                    Console.WriteLine($"  ✓ {resName} → {resized.Width}x{resized.Height} saved");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ✗ Error processing file: {ex.Message}");
            }
        }

        sw.Stop();
        Console.WriteLine("\nDone!");
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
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
