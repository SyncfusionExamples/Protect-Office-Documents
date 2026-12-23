using ProtectOfficeDocuments.Protection;
using Syncfusion.Licensing;

bool decrypt = args.Length > 0 && args[0] == "--decrypt";
if (decrypt)
    args = args[1..];

if (args.Length < 2 || args.Length > 3)
{
    Console.Error.WriteLine("Usage: ProtectOfficeDocuments [--decrypt] <inputFile> <password> [outputFile]");
    return 1;
}

string inputPath = Path.GetFullPath(args[0]);
string password = args[1];
string? outputPath = args.Length == 3 ? Path.GetFullPath(args[2]) : null;
bool outputExisted = outputPath is not null && File.Exists(outputPath);

try
{
    if (string.IsNullOrWhiteSpace(password))
        throw new ArgumentException("Password must not be empty.");
    if (!File.Exists(inputPath))
        throw new FileNotFoundException($"Input file not found: {inputPath}");

    string? key = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
    if (!string.IsNullOrEmpty(key))
        SyncfusionLicenseProvider.RegisterLicense(key);

    IDocumentProtection protection = DocumentProtectionFactory.Create(inputPath);
    bool isZip = Path.GetExtension(inputPath).Equals(".zip", StringComparison.OrdinalIgnoreCase);
    bool isImage = protection is ImageProtection && !isZip;
    if (decrypt && isImage)
        throw new ArgumentException("To decrypt an image, pass the protected .zip file.");
    if (!decrypt && isZip)
        throw new ArgumentException("A .zip file can only be used with --decrypt.");

    string extension = protection.GetOutputExtension(inputPath, password, decrypt);
    if (outputPath is null)
    {
        outputPath = Path.Combine(Path.GetDirectoryName(inputPath)!,
            Path.GetFileNameWithoutExtension(inputPath) + (decrypt ? "_decrypted" : "_protected") + extension);
        outputExisted = File.Exists(outputPath);
    }

    if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Output path must differ from the input path.");
    if (!string.Equals(extension, Path.GetExtension(outputPath), StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException($"Output file must have the extension '{extension}'.");

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    if (decrypt)
        protection.Unprotect(inputPath, outputPath, password);
    else
        protection.Protect(inputPath, outputPath, password);
    Console.WriteLine($"{(decrypt ? "Decrypted" : "Protected")} file saved to: {outputPath}");
    return 0;
}
catch (Exception ex)
{
    // Do not leave a partial or unprotected file behind.
    if (outputPath is not null && !outputExisted && File.Exists(outputPath))
        File.Delete(outputPath);
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
