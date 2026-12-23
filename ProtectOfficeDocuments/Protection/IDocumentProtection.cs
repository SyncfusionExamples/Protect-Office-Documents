namespace ProtectOfficeDocuments.Protection;

public interface IDocumentProtection
{
    /// <summary>Opens the input file, encrypts it with the password and saves it to the output path.</summary>
    void Protect(string inputPath, string outputPath, string password);

    /// <summary>Opens a protected file with the password and saves it without encryption.</summary>
    void Unprotect(string inputPath, string outputPath, string password);

    /// <summary>Extension of the file that Protect or Unprotect writes. Documents keep their own.</summary>
    string GetOutputExtension(string inputPath, string password, bool decrypt) => Path.GetExtension(inputPath);
}
