using Syncfusion.Compression.Zip;

namespace ProtectOfficeDocuments.Protection;

/// <summary>Images have no password feature of their own, so they are stored in an AES-256 encrypted zip.</summary>
public class ImageProtection : IDocumentProtection
{
    public static readonly string[] ImageExtensions =
        { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff" };

    public void Protect(string inputPath, string outputPath, string password)
    {
        // Syncfusion 36.1.28 writes weak ZipCrypto, even when AES-256 is requested, if the items
        // were just added. Saving the archive and opening it again before Protect gives real AES-256.
        // The unprotected copy stays in memory only.
        using MemoryStream image = new(File.ReadAllBytes(inputPath));
        using MemoryStream plainZip = new();
        using (ZipArchive plain = new())
        {
            plain.AddItem(Path.GetFileName(inputPath), image, false, Syncfusion.Compression.FileAttributes.Normal);
            plain.Save(plainZip, false);
        }

        plainZip.Position = 0;
        using ZipArchive archive = new();
        archive.Open(plainZip, false);
        archive.Protect(password, EncryptionAlgorithm.AES256);
        archive.Save(outputPath);
    }

    public void Unprotect(string inputPath, string outputPath, string password)
    {
        using ZipArchive archive = OpenProtected(inputPath, password);
        ZipArchiveItem item = GetImageItem(archive);
        // Read everything first, so a failure does not leave a partial output file.
        using MemoryStream image = new();
        item.DataStream.Position = 0;
        item.DataStream.CopyTo(image);
        File.WriteAllBytes(outputPath, image.ToArray());
    }

    public string GetOutputExtension(string inputPath, string password, bool decrypt)
    {
        if (!decrypt)
            return ".zip";

        using ZipArchive archive = OpenProtected(inputPath, password);
        return Path.GetExtension(GetImageItem(archive).ItemName);
    }

    private static ZipArchive OpenProtected(string path, string password)
    {
        // AES entries made by Syncfusion store 0 as the CRC (the AE-2 zip format), and its own
        // CRC check then rejects them. Turn that check off so the archive can be read back.
        ZipArchive archive = new() { CheckCrc = false };
        archive.Open(path, password);
        return archive;
    }

    // The entry name is never used as a path; only its extension is taken.
    private static ZipArchiveItem GetImageItem(ZipArchive archive)
    {
        if (archive.Count != 1 ||
            !ImageExtensions.Contains(Path.GetExtension(archive[0].ItemName).ToLowerInvariant()))
            throw new NotSupportedException("The zip file must contain exactly one image.");
        return archive[0];
    }
}
