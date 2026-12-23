# Protect-Office-Documents
Examples demonstrating protection and security features for Office documents.

## ProtectOfficeDocuments

A console app that password-protects Word, Excel, PowerPoint and PDF files with Syncfusion libraries.

    dotnet run --project ProtectOfficeDocuments -- <inputFile> <password> [outputFile]

- The file type is detected from the extension (.doc, .docx, .docm, .dotx, .xls, .xlsx, .xlsm, .pptx, .pdf).
- If you leave out the output file, the app writes `<name>_protected.<ext>` next to the input.
- Set `SYNCFUSION_LICENSE_KEY` to register your Syncfusion license.
- Each format has its own class that implements `IDocumentProtection`. `DocumentProtectionFactory` picks the class.
