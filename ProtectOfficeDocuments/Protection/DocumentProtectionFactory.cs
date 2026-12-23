namespace ProtectOfficeDocuments.Protection;

public static class DocumentProtectionFactory
{
    public static readonly string[] SupportedExtensions =
        { ".doc", ".docx", ".docm", ".dotx", ".xls", ".xlsx", ".xlsm", ".pptx", ".pdf",
          ".png", ".jpg", ".jpeg", ".bmp", ".gif", ".tif", ".tiff", ".zip" };

    public static IDocumentProtection Create(string filePath) =>
        Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".doc" or ".docx" or ".docm" or ".dotx" => new WordProtection(),
            ".xls" or ".xlsx" or ".xlsm" => new ExcelProtection(),
            ".pptx" => new PowerPointProtection(),
            ".pdf" => new PdfProtection(),
            ".zip" => new ImageProtection(),
            var ext when ImageProtection.ImageExtensions.Contains(ext) => new ImageProtection(),
            var ext => throw new NotSupportedException(
                $"Unsupported file type '{ext}'. Supported: {string.Join(", ", SupportedExtensions)}")
        };
}
