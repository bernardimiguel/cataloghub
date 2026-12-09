using System.Globalization;
using System.Text;

using CatalogHub.Application.Spreadsheets;
using CatalogHub.Infrastructure.Spreadsheets;

namespace CatalogHub.Infrastructure.Tests.Spreadsheets;

public sealed class ExcelSpreadsheetReaderTests
{
    private const string TestDataFolder = "TestData";

    private readonly ExcelSpreadsheetReader _reader = new();

    [Theory]
    [InlineData("products.xlsx")]
    [InlineData("products.xls")]
    public void Read_WithValidFile_ReturnsHeadersAndRows(string fileName)
    {
        using var content = OpenTestFile(fileName);

        var spreadsheet = _reader.Read(content, fileName);

        string[] expectedHeaders = ["Sku", "Name", "Description", "PRICE", "Stock", "Notes"];
        Assert.Equal(expectedHeaders, spreadsheet.Headers);
        Assert.Equal(3, spreadsheet.Rows.Count);
        Assert.Equal("Twin Mill", spreadsheet.Rows[0].Cells["Name"]);
        Assert.Null(spreadsheet.Rows[1].Cells["Sku"]);
    }

    [Theory]
    [InlineData("products.xlsx")]
    [InlineData("products.xls")]
    public void Read_WithEmptyRow_SkipsRowAndKeepsRowNumbers(string fileName)
    {
        using var content = OpenTestFile(fileName);

        var spreadsheet = _reader.Read(content, fileName);

        int[] expectedNumbers = [2, 3, 5];
        Assert.Equal(expectedNumbers, spreadsheet.Rows.Select(row => row.Number));
    }

    [Theory]
    [InlineData("products.xlsx")]
    [InlineData("products.xls")]
    public void Read_WithDifferentHeaderCase_FindsCell(string fileName)
    {
        using var content = OpenTestFile(fileName);

        var spreadsheet = _reader.Read(content, fileName);

        Assert.Equal("Twin Mill", spreadsheet.Rows[0].Cells["NAME"]);
    }

    [Theory]
    [InlineData("products.xlsx")]
    [InlineData("products.xls")]
    public void Read_WithDecimalCell_ReturnsTextWithDot(string fileName)
    {
        using var content = OpenTestFile(fileName);

        var spreadsheet = _reader.Read(content, fileName);

        Assert.Equal("89.9", spreadsheet.Rows[0].Cells["PRICE"]);
    }

    [Fact]
    public void Read_WithUnsupportedExtension_ThrowsUnsupportedSpreadsheetFormatException()
    {
        using var content = new MemoryStream();

        var exception = Assert.Throws<UnsupportedSpreadsheetFormatException>(() => _reader.Read(content, "products.pdf"));

        Assert.Equal("products.pdf", exception.FileName);
    }

    [Theory]
    [InlineData("products.xlsx")]
    [InlineData("products.xls")]
    public void Read_WithInvalidContent_ThrowsUnsupportedSpreadsheetFormatException(string fileName)
    {
        using var content = new MemoryStream(Encoding.UTF8.GetBytes("This is not a spreadsheet."));

        Assert.Throws<UnsupportedSpreadsheetFormatException>(() => _reader.Read(content, fileName));
    }

    private static FileStream OpenTestFile(string fileName)
    {
        return File.OpenRead(Path.Combine(AppContext.BaseDirectory, TestDataFolder, fileName));
    }
}
