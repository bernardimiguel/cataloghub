# 2. Spreadsheet reading with ExcelDataReader

Date: 2026-12-08

## Status

Accepted

## Context

The import needs to read `.xls` files (the old binary format, still widely used) and `.xlsx` files.

The options considered were:

- ClosedXML: reads and writes, but only `.xlsx`.
- EPPlus: requires a commercial license since version 5.
- NPOI: reads both formats, but has a more verbose API.
- ExcelDataReader: read-only, but reads both formats and has an MIT license.

## Decision

We will use ExcelDataReader in the Infrastructure layer, behind an Application interface.

## Consequences

- A single package reads both formats, row by row, with low memory usage.
- It doesn't write spreadsheets. A spreadsheet template will need another library in Part 2.
- `.xls` files require registering the encoding provider (`CodePagesEncodingProvider`) at startup.
