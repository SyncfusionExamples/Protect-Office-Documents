namespace ProtectOfficeDocuments.Protection;

public interface IDocumentProtection
{
    /// <summary>Opens the input file, encrypts it with the password and saves it to the output path.</summary>
    void Protect(string inputPath, string outputPath, string password);
}
