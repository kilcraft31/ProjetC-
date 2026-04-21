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

    static readonly Dictionary<string, (int W, int H)> Formats = new()
    {
        { "1080p", (1920, 1080) },
        { "720p",  (1280, 720)  },
        { "480p",  (854,  480)  },
    };

    public static void Run(string[] args)
    {
        var chrono = Stopwatch.StartNew();

        string dossierSource = args != null && args.Length > 0 ? args[0] : @"C:\Users\kilia\Pictures\Exercice_C#\Model";
        string dossierSortie = args != null && args.Length > 1 ? args[1] : @"C:\Users\kilia\Pictures\Exercice_C#\ResultatParallel";

        if (!Directory.Exists(dossierSource))
        {
            Console.WriteLine($"Dossier introuvable : {dossierSource}");
            return;
        }

        Directory.CreateDirectory(dossierSortie);

        var extensionsAcceptees = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            { ".jpg", ".jpeg", ".png", ".bmp" };

        var images = Directory.GetFiles(dossierSource)
                              .Where(f => extensionsAcceptees.Contains(Path.GetExtension(f)))
                              .ToArray();

        if (images.Length == 0)
        {
            Console.WriteLine("Aucune image trouvée dans le dossier source.");
            return;
        }

        Console.WriteLine($"{images.Length} image(s) trouvée(s), démarrage en parallèle...\n");

        var formatsExport = new (ImageFormat Format, string Ext)[]
        {
            (ImageFormat.Jpeg, ".jpg")
        };

        var optionsFichiers = new ParallelOptions
        { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount) };

        Parallel.ForEach(images, optionsFichiers, fichier =>
        {
            Console.WriteLine($"→ {Path.GetFileName(fichier)}");
            try
            {
                byte[] octets = File.ReadAllBytes(fichier);

                var combinaisons = Formats
                    .SelectMany(res => formatsExport.Select(fmt =>
                        (NomFormat: res.Key, Taille: res.Value, Format: fmt.Format, Ext: fmt.Ext)))
                    .ToArray();

                var optionsInternes = new ParallelOptions
                { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount / 2) };

                Parallel.ForEach(combinaisons, optionsInternes, combo =>
                {
                    try
                    {
                        using var ms = new MemoryStream(octets);
                        using var original = Image.FromStream(ms);

                        var (largeurCible, hauteurCible) = combo.Taille;
                        using var redimensionnee = Redimensionner(original, largeurCible, hauteurCible);

                        string nomBase = Path.GetFileNameWithoutExtension(fichier);
                        string nomFichier = $"{nomBase}_{combo.NomFormat}{combo.Ext}";
                        string cheminSortie = Path.Combine(dossierSortie, nomFichier);

                        if (combo.Format.Equals(ImageFormat.Jpeg))
                        {
                            var codec = TrouverCodec(ImageFormat.Jpeg);
                            var parametres = new EncoderParameters(1);
                            parametres.Param[0] = new EncoderParameter(Encoder.Quality, 90L);
                            redimensionnee.Save(cheminSortie, codec, parametres);
                        }
                        else
                        {
                            redimensionnee.Save(cheminSortie, combo.Format);
                        }

                        Console.WriteLine($"   ✓ {combo.NomFormat} {combo.Ext} — {redimensionnee.Width}x{redimensionnee.Height}px");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"   ✗ Erreur sur {Path.GetFileName(fichier)} ({combo.NomFormat}{combo.Ext}) : {ex.Message}");
                    }
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ Impossible de lire {Path.GetFileName(fichier)} : {ex.Message}");
            }
        });

        chrono.Stop();
        Console.WriteLine($"\nTerminé en {chrono.ElapsedMilliseconds} ms.");
    }

    static Bitmap Redimensionner(Image original, int largeurMax, int hauteurMax)
    {
        float ratio = Math.Min((float)largeurMax / original.Width,
                               (float)hauteurMax / original.Height);

        int nouvelleLargeur = Math.Max(1, (int)(original.Width * ratio));
        int nouvelleHauteur = Math.Max(1, (int)(original.Height * ratio));

        var bitmap = new Bitmap(nouvelleLargeur, nouvelleHauteur);
        bitmap.SetResolution(original.HorizontalResolution, original.VerticalResolution);

        using var g = Graphics.FromImage(bitmap);

        g.CompositingMode = CompositingMode.SourceCopy;
        g.CompositingQuality = CompositingQuality.HighQuality;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.SmoothingMode = SmoothingMode.HighQuality;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        using var attrs = new ImageAttributes();
        attrs.SetWrapMode(WrapMode.TileFlipXY);

        g.DrawImage(original,
            new Rectangle(0, 0, nouvelleLargeur, nouvelleHauteur),
            0, 0, original.Width, original.Height,
            GraphicsUnit.Pixel, attrs);

        return bitmap;
    }

    static ImageCodecInfo TrouverCodec(ImageFormat format)
    {
        return ImageCodecInfo.GetImageEncoders()
                             .FirstOrDefault(c => c.FormatID == format.Guid)
               ?? ImageCodecInfo.GetImageEncoders()[0];
    }
}