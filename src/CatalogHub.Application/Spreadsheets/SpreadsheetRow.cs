namespace CatalogHub.Application.Spreadsheets;

public sealed record SpreadsheetRow(int Number, IReadOnlyDictionary<string, string?> Cells);
