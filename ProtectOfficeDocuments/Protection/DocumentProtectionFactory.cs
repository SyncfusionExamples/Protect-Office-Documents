namespace ProtectOfficeDocuments.Protection;

public static class DocumentProtectionFactory
{
    public static readonly string[] SupportedExtensions =
        { ".doc", ".docx", ".docm", ".dotx", ".xls", ".xlsx", ".xlsm", ".pptx", ".pdf" };

    public static IDocumentProtection Create(string filePath) =>
        Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".doc" or ".docx" or ".docm" or ".dotx" => new WordProtection(),
            ".xls" or ".xlsx" or ".xlsm" => new ExcelProtection(),
            ".pptx" => new PowerPointProtection(),
            ".pdf" => new PdfProtection(),
            var ext => throw new NotSupportedException(
                $"Unsupported file type '{ext}'. Supported: {string.Join(", ", SupportedExtensions)}")
        };
}
