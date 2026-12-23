# Protect-Office-Documents
Examples demonstrating protection and security features for Office documents.

## ProtectOfficeDocuments

A console app that password-protects Word, Excel, PowerPoint, PDF and image files with Syncfusion libraries.

    dotnet run --project ProtectOfficeDocuments -- <inputFile> <password> [outputFile]
    dotnet run --project ProtectOfficeDocuments -- --decrypt <inputFile> <password> [outputFile]

- The file type is detected from the extension (.doc, .docx, .docm, .dotx, .xls, .xlsx, .xlsm, .pptx, .pdf, .png, .jpg, .jpeg, .bmp, .gif, .tif, .tiff).
- Images are stored in an AES-256 encrypted zip (`<name>_protected.zip`). Decrypt that zip to get the image back.
- `--decrypt` removes the password and writes `<name>_decrypted.<ext>` unless you name an output file.
- If you leave out the output file, the app writes `<name>_protected.<ext>` next to the input.
- Set `SYNCFUSION_LICENSE_KEY` to register your Syncfusion license.
- Each format has its own class that implements `IDocumentProtection`. `DocumentProtectionFactory` picks the class.
