using Syncfusion.Pdf.Parsing;
using Syncfusion.Pdf.Security;

namespace ProtectOfficeDocuments.Protection;

public class PdfProtection : IDocumentProtection
{
    public void Protect(string inputPath, string outputPath, string password)
    {
        using PdfLoadedDocument document = new(inputPath);
        PdfSecurity security = document.Security;
        security.KeySize = PdfEncryptionKeySize.Key256Bit;
        security.Algorithm = PdfEncryptionAlgorithm.AES;
        security.UserPassword = password;
        document.Save(outputPath);
    }

    public void Unprotect(string inputPath, string outputPath, string password)
    {
        using PdfLoadedDocument document = new(inputPath, password);
        document.Security.OwnerPassword = string.Empty;
        document.Security.UserPassword = string.Empty;
        document.Save(outputPath);
    }
}
