# Spreadsheet Import

This document describes the spreadsheet format accepted by the `POST /products/import` endpoint.

## File

- `.xls` and `.xlsx` files are accepted.
- Only the first sheet is read.
- The first row is the header, and data starts on the second row.
- Empty rows are ignored.

## Columns

Columns are matched by header name, case-insensitive. Extra columns are ignored.

| Column | Required | Rule |
| --- | --- | --- |
| `Sku` | No | When empty, a SKU is generated |
| `Name` | Yes | 100 characters max |
| `Description` | No | Free text |
| `Price` | Yes | Must be greater than zero |
| `Stock` | Yes | Integer, zero or greater |

## Existing Products

When the SKU already exists, the product is updated with the spreadsheet values. Importing the same file twice has the same result.

## Errors

- **File errors:** when the file format is not supported or a required column is missing, nothing is imported.
- **Row errors:** when a row has an invalid value, only that row is skipped. The report shows the row number as it appears in the spreadsheet, the column and the reason.
