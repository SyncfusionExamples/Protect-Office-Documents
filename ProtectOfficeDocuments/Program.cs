// Password-protects a file, or removes the password again.
//
//   ProtectOfficeDocuments <inputFile> <password> [outputFile]              protect
//   ProtectOfficeDocuments --decrypt <inputFile> <password> [outputFile]    decrypt
//
// Run with --help for the supported file types and the output names.
// Exit code: 0 on success, 1 on any error.

using ProtectOfficeDocuments.Protection;
using Syncfusion.Licensing;

const string Help = """
    Password-protects a file, or removes the password again.

    Usage:
      ProtectOfficeDocuments <inputFile> <password> [outputFile]
      ProtectOfficeDocuments --decrypt <inputFile> <password> [outputFile]

    Arguments are read by position: the second one is always the password.

    Supported files:
      Word         .doc .docx .docm .dotx
      Excel        .xls .xlsx .xlsm
      PowerPoint   .pptx
      PDF          .pdf
      Images       .png .jpg .jpeg .bmp .gif .tif .tiff  (protected as an AES-256 .zip)
      Zip          .zip  (encrypted with AES-256)

    Output, when outputFile is left out (written next to the input):
      protect      <name>_protected with the same extension (.zip for images)
      decrypt      <name>_decrypted with the same extension
      decrypt zip  the image file if the zip holds a single image,
                   otherwise a folder named <name>_decrypted
    An existing output file is overwritten. An existing output folder is not.

    Limits:
      .doc and .xls passwords can be at most 15 characters, and their encryption is weak.
      Use .docx or .xlsx for sensitive content.

    Examples:
      ProtectOfficeDocuments report.docx MyPassword
      ProtectOfficeDocuments --decrypt report_protected.docx MyPassword
      ProtectOfficeDocuments photo.png MyPassword photo.zip

    Set the SYNCFUSION_LICENSE_KEY environment variable to register your Syncfusion license.
    """;

if (args is ["--help"] or ["-h"])
{
    Console.WriteLine(Help);
    return 0;
}

// --decrypt is recognized only as the first argument.
bool decrypt = args is ["--decrypt", ..];
string[] values = decrypt ? args[1..] : args;

if (values.Length is < 2 or > 3)
{
    Console.Error.WriteLine(Help);
    return 1;
}

// Set once the output path is known, so that a failed run can remove what it created.
string? createdFile = null;

try
{
    string inputPath = Path.GetFullPath(values[0]);
    string password = values[1];

    if (string.IsNullOrWhiteSpace(password))
        throw new ArgumentException("Password must not be empty.");
    if (!File.Exists(inputPath))
        throw new FileNotFoundException($"Input file not found: {inputPath}");

    string? key = Environment.GetEnvironmentVariable("SYNCFUSION_LICENSE_KEY");
    if (!string.IsNullOrEmpty(key))
        SyncfusionLicenseProvider.RegisterLicense(key);

    // The input's extension selects the class that handles it.
    IDocumentProtection protection = DocumentProtectionFactory.Create(inputPath);
    if (decrypt && protection is ImageProtection)
        throw new ArgumentException("To decrypt an image, pass the protected .zip file.");

    // An empty extension means the output is a folder.
    string extension = protection.GetOutputExtension(inputPath, password, decrypt);
    string outputPath = values.Length == 3
        ? Path.GetFullPath(values[2])
        : Path.Combine(Path.GetDirectoryName(inputPath)!,
            Path.GetFileNameWithoutExtension(inputPath) + (decrypt ? "_decrypted" : "_protected") + extension);

    if (string.Equals(inputPath, outputPath, StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException("Output path must differ from the input path.");
    if (extension.Length > 0 && !string.Equals(extension, Path.GetExtension(outputPath), StringComparison.OrdinalIgnoreCase))
        throw new ArgumentException($"Output file must have the extension '{extension}'.");

    Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
    if (!File.Exists(outputPath))
        createdFile = outputPath;

    if (decrypt)
        protection.Unprotect(inputPath, outputPath, password);
    else
        protection.Protect(inputPath, outputPath, password);

    Console.WriteLine($"{(decrypt ? "Decrypted" : "Protected")} output saved to: {outputPath}");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error: {ex.Message}");
    DeletePartialFile(createdFile);
    return 1;
}

// Removes a half-written file that this run created. A file that existed before the run is not
// deleted, but it may already have been overwritten.
static void DeletePartialFile(string? path)
{
    if (path is null || !File.Exists(path))
        return;

    try
    {
        File.Delete(path);
    }
    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
    {
        // A library can still hold the file open after it fails.
        Console.Error.WriteLine($"Could not delete the incomplete file: {path}");
    }
}
