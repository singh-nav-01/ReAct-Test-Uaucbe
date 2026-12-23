using ClosedXML.Excel;
using System;
using System.Data;

namespace Petronas.Domain.Helpers
{
    public static class CloseExcelHelper
    {
        public static void AddDatatableWithMultyRow(IXLWorksheet worksheet, DataTable dt, string columnMulty)
        {
            if (string.IsNullOrEmpty(columnMulty) || !dt.Columns.Contains(columnMulty))
                return;

            var columns = dt.Columns;
            var rows = dt.Rows;
            var countColumns = columns.Count;
            var countRows = rows.Count;

            int rowIndex = 1;
            int columnMultyIndex = 0;
            var backgroundHeaderColor = XLColor.FromHtml("#4f81bd");
            for (int col = 1; col <= countColumns; col++)
            {
                worksheet.Cell(rowIndex, col).Value = columns[col - 1].ColumnName;
                worksheet.Cell(rowIndex, col).Style.Fill.SetBackgroundColor(backgroundHeaderColor);
                worksheet.Cell(rowIndex, col).Style.Font.FontColor = XLColor.White;
                worksheet.Cell(rowIndex, col).Style.Font.Bold = true;

                if (columns[col - 1].ColumnName == columnMulty)
                {
                    columnMultyIndex = col;
                }
            }
            rowIndex++;

            for (int row = 0; row < countRows; row++)
            {
                var rowVal = rows[row][columnMultyIndex - 1];
                var cellMultyValue = rowVal == null ? "" : rowVal.ToString();
                var arrCellMultyValue = cellMultyValue.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                if (string.IsNullOrWhiteSpace(cellMultyValue) || arrCellMultyValue.Length == 1)
                {
                    for (int col = 1; col <= countColumns; col++)
                    {
                        worksheet.Cell(rowIndex, col).Value = rows[row][col - 1];
                    }
                    rowIndex++;
                }
                else
                {
                    int firstRow = rowIndex;
                    for (int col = 1; col <= countColumns; col++)
                    {
                        if (col != columnMultyIndex)
                            worksheet.Cell(rowIndex, col).Value = rows[row][col - 1];
                    }
                    foreach (var multyValue in arrCellMultyValue)
                    {
                        worksheet.Cell(rowIndex, columnMultyIndex).Value = multyValue;
                        rowIndex++;
                    }
                    int lastRow = rowIndex - 1;

                    // Merge cell
                    for (int col = 1; col <= countColumns; col++)
                    {
                        if (col != columnMultyIndex)
                            worksheet.Range(firstRow, col, lastRow, col).Merge();
                    }
                }
            }

            worksheet.RowsUsed().AdjustToContents();
            worksheet.ColumnsUsed().AdjustToContents();
            worksheet.SetAutoFilter();
            //var table = worksheet.RangeUsed().CreateTable();
            //table.Theme = XLTableTheme.TableStyleMedium2;
        }
    }
}
