namespace CatalogHub.Application.Spreadsheets;

public sealed class UnsupportedSpreadsheetFormatException(string fileName)
    : Exception($"The file '{fileName}' is not a supported spreadsheet. Use .xls or .xlsx.")
{
    public string FileName { get; } = fileName;
}
