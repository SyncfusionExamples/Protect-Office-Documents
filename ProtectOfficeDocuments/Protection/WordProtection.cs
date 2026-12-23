using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;

namespace ProtectOfficeDocuments.Protection;

public class WordProtection : IDocumentProtection
{
    public void Protect(string inputPath, string outputPath, string password)
    {
        FormatType format = GetFormat(inputPath);
        using FileStream input = new(inputPath, FileMode.Open, FileAccess.Read);
        using WordDocument document = new(input, format);
        document.EncryptDocument(password);
        using FileStream output = new(outputPath, FileMode.Create, FileAccess.ReadWrite);
        document.Save(output, format);
    }

    public void Unprotect(string inputPath, string outputPath, string password)
    {
        FormatType format = GetFormat(inputPath);
        using FileStream input = new(inputPath, FileMode.Open, FileAccess.Read);
        using WordDocument document = new();
        document.Open(input, format, password);
        using FileStream output = new(outputPath, FileMode.Create, FileAccess.ReadWrite);
        document.Save(output, format);
    }

    private static FormatType GetFormat(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".doc" => FormatType.Doc,
            ".dotx" => FormatType.Dotx,
            ".docm" => FormatType.Docm,
            _ => FormatType.Docx
        };
}
