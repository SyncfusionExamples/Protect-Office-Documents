using Syncfusion.Presentation;

namespace ProtectOfficeDocuments.Protection;

public class PowerPointProtection : IDocumentProtection
{
    public void Protect(string inputPath, string outputPath, string password)
    {
        using IPresentation presentation = Presentation.Open(inputPath);
        presentation.Encrypt(password);
        presentation.Save(outputPath);
    }

    public void Unprotect(string inputPath, string outputPath, string password)
    {
        using IPresentation presentation = Presentation.Open(inputPath, password);
        presentation.RemoveEncryption();
        presentation.Save(outputPath);
    }
}
