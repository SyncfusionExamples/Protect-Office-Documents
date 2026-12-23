using ProtectOfficeDocuments.Protection;
using Syncfusion.Licensing;

if (args.Length < 2 || args.Length > 3)
{
    Console.Error.WriteLine("Usage: ProtectOfficeDocuments <inputFile> <password> [outputFile]");
    return 1;
}

string inputPath = Path.GetFullPath(args[0]);
string password = args[1];
string outputPath = Path.GetFullPath(args.Length == 3
    ? args[2]
    : Path.Combine(Path.GetDirectoryName(inputPath)!,
        Path.GetFileNameWithoutExtension(inputPath) + "_protected" + Path.GetExtension(inputPath)));

try
{
    if (string.IsNullOrWhiteSpace(password))
        throw new ArgumentException("Password must not be empty.");
    if (!File.Exists(inputPath))
        throw new FileNotFoundException($"Input file not found: {inputPath}");
    if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Output path must differ from the input path.");

    string? key = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
    if (!string.IsNullOrEmpty(key))
        SyncfusionLicenseProvider.RegisterLicense(key);

    IDocumentProtection protection = DocumentProtectionFactory.Create(inputPath);
    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    protection.Protect(inputPath, outputPath, password);
    Console.WriteLine($"Protected document saved to: {outputPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    return 1;
}
