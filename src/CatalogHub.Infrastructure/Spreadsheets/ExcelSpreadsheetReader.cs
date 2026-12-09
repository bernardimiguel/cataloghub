using System.Globalization;
using System.Text;

using CatalogHub.Application.Spreadsheets;

using ExcelDataReader;
using ExcelDataReader.Exceptions;

namespace CatalogHub.Infrastructure.Spreadsheets;

internal sealed class ExcelSpreadsheetReader : ISpreadsheetReader
{
    private const int HeaderRowNumber = 1;
    private const string XlsExtension = ".xls";
    private const string XlsxExtension = ".xlsx";

    static ExcelSpreadsheetReader()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public Spreadsheet Read(Stream content, string fileName)
    {
        ArgumentNullException.ThrowIfNull(content);

        using var reader = CreateReader(content, fileName);

        if (!reader.Read())
        {
            return new Spreadsheet([], []);
        }

        var headers = ReadHeaders(reader);
        var rows = new List<SpreadsheetRow>();
        var rowNumber = HeaderRowNumber;

        while (reader.Read())
        {
            rowNumber++;

            var cells = ReadCells(reader, headers);

            if (cells.Values.All(string.IsNullOrWhiteSpace))
            {
                continue;
            }

            rows.Add(new SpreadsheetRow(rowNumber, cells));
        }

        return new Spreadsheet(headers, rows);
    }

    private static IExcelDataReader CreateReader(Stream content, string fileName)
    {
        try
        {
            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                XlsxExtension => ExcelReaderFactory.CreateOpenXmlReader(content),
                XlsExtension => ExcelReaderFactory.CreateBinaryReader(content),
                _ => throw new UnsupportedSpreadsheetFormatException(fileName)
            };
        }
        catch (HeaderException)
        {
            throw new UnsupportedSpreadsheetFormatException(fileName);
        }
    }

    private static List<string> ReadHeaders(IExcelDataReader reader)
    {
        var headers = new List<string>();

        for (var column = 0; column < reader.FieldCount; column++)
        {
            headers.Add(ToText(reader.GetValue(column))?.Trim() ?? string.Empty);
        }

        return headers;
    }

    private static Dictionary<string, string?> ReadCells(IExcelDataReader reader, List<string> headers)
    {
        var cells = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        for (var column = 0; column < headers.Count; column++)
        {
            if (headers[column].Length > 0)
            {
                cells.TryAdd(headers[column], ToText(reader.GetValue(column)));
            }
        }

        return cells;
    }

    private static string? ToText(object? value)
    {
        return value is null ? null : Convert.ToString(value, CultureInfo.InvariantCulture);
    }
}
