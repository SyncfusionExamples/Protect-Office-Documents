using Syncfusion.Compression.Zip;

namespace ProtectOfficeDocuments.Protection;

/// <summary>Images have no password feature of their own, so they are stored in an AES-256 encrypted zip.</summary>
public class ImageProtection : IDocumentProtection
{
    public static readonly string[] ImageExtensions =
        { ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff" };

    public void Protect(string inputPath, string outputPath, string password)
    {
        using MemoryStream image = new(File.ReadAllBytes(inputPath));
        using ZipArchive archive = new();
        archive.AddItem(Path.GetFileName(inputPath), image, false, Syncfusion.Compression.FileAttributes.Normal);
        ZipProtection.SaveProtected(archive, outputPath, password);
    }

    public void Unprotect(string inputPath, string outputPath, string password) =>
        throw new NotSupportedException("To decrypt an image, pass the protected .zip file.");

    public string GetOutputExtension(string inputPath, string password, bool decrypt) => ".zip";
}
