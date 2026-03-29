namespace Infrastructure.Export
{
    public interface IExcelExportService
    {
        Task<byte[]> ExportAsync(string sheetName, string[] headers, IEnumerable<object?[]> rows);
    }
}
