using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class ImageResizer
{
    // 3 formats de dimention
    static readonly Dictionary<string, (int W, int H)> Formats = new()
    {
        { "1080p", (1920, 1080) },
        { "720p",  (1280, 720)  },
        { "480p",  (854,  480)  },
    };

    static void Main(string[] args)
    {
        var chrono = Stopwatch.StartNew();

        string dossierSource = args.Length > 0 ? args[0] : @"C:\Users\kilia\Pictures\Exercice_C#\Model";
        string dossierSortie = args.Length > 1 ? args[1] : @"C:\Users\kilia\Pictures\Exercice_C#\Resultat";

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

        Console.WriteLine($"{images.Length} image(s) trouvée(s), démarrage du redimensionnement...\n");

        foreach (var fichier in images)
        {
            Console.WriteLine($"→ {Path.GetFileName(fichier)}");
            try
            {
                using var original = Image.FromFile(fichier);

                foreach (var (nomFormat, (largeurCible, hauteurCible)) in Formats)
                {
                    using var redimensionnee = Redimensionner(original, largeurCible, hauteurCible);

                    string cheminSortie = Path.Combine(dossierSortie,
                        $"{Path.GetFileNameWithoutExtension(fichier)}_{nomFormat}.jpg");

                    // encode en JPEG
                    var codec = TrouverCodec(ImageFormat.Jpeg);
                    var parametres = new EncoderParameters(1);
                    parametres.Param[0] = new EncoderParameter(Encoder.Quality, 90L);

                    redimensionnee.Save(cheminSortie, codec, parametres);
                    Console.WriteLine($"   ✓ {nomFormat} — {redimensionnee.Width}x{redimensionnee.Height}px");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   ✗ Erreur : {ex.Message}");
            }
        }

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