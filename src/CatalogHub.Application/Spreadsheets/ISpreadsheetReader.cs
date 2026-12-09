namespace CatalogHub.Application.Spreadsheets;

public interface ISpreadsheetReader
{
    Spreadsheet Read(Stream content, string fileName);
}
