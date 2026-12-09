namespace CatalogHub.Application.Spreadsheets;

public sealed record Spreadsheet(IReadOnlyList<string> Headers, IReadOnlyList<SpreadsheetRow> Rows);
