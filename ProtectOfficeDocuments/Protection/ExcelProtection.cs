using Syncfusion.XlsIO;

namespace ProtectOfficeDocuments.Protection;

public class ExcelProtection : IDocumentProtection
{
    public void Protect(string inputPath, string outputPath, string password)
    {
        using ExcelEngine engine = new();
        IApplication application = engine.Excel;
        bool isXls = Path.GetExtension(inputPath).Equals(".xls", StringComparison.OrdinalIgnoreCase);
        application.DefaultVersion = isXls ? ExcelVersion.Excel97to2003 : ExcelVersion.Xlsx;
        IWorkbook workbook = application.Workbooks.Open(inputPath);
        try
        {
            workbook.PasswordToOpen = password;
            workbook.SaveAs(outputPath);
        }
        finally
        {
            workbook.Close();
        }
    }
}
