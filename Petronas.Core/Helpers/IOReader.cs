using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.IO;
using System.Linq;

namespace Petronas.Core.Helpers
{
    public static class IOReader
    {
        public static SpreadsheetDocument LoadDocument(string inputPath)
        {
            SpreadsheetDocument document =
                SpreadsheetDocument.Open(inputPath, false);
            return document;
        }

        /// <summary>
        /// Vuna3
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static SpreadsheetDocument LoadDocumentByStream(Stream stream)
        {
            SpreadsheetDocument document =
                SpreadsheetDocument.Open(stream, true);
            return document;
        }

        public static string GetCellValue(SpreadsheetDocument document, Sheet theSheet, string addressName)
        {
            string value = null;

            WorkbookPart wbPart = document.WorkbookPart;

            var wsPart =
                (WorksheetPart)(wbPart.GetPartById(theSheet.Id));
            Cell theCell = wsPart.Worksheet.Descendants<Cell>().FirstOrDefault(c => c.CellReference == addressName);

            if (theCell != null)
            {
                value = theCell.InnerText;

                if (theCell.DataType != null)
                {
                    switch (theCell.DataType.Value)
                    {
                        case CellValues.SharedString:
                            var stringTable = wbPart.
                                GetPartsOfType<SharedStringTablePart>().FirstOrDefault();
                            if (stringTable != null)
                            {
                                value = stringTable.SharedStringTable.
                                    ElementAt(int.Parse(value)).InnerText;
                            }
                            break;

                        case CellValues.Boolean:
                            switch (value)
                            {
                                case "0":
                                    value = "FALSE";
                                    break;
                                default:
                                    value = "TRUE";
                                    break;
                            }
                            break;
                    }
                }
            }

            return value;
        }

        public static string GetCellValue(SpreadsheetDocument document, Cell cell)
        {
            string value = null;

            if (cell != null)
            {
                value = cell.InnerText;

                if (cell.DataType != null)
                {
                    switch (cell.DataType.Value)
                    {
                        case CellValues.SharedString:
                            var stringTable = document.WorkbookPart.
                                GetPartsOfType<SharedStringTablePart>().FirstOrDefault();
                            if (stringTable != null)
                            {
                                value = stringTable.SharedStringTable.
                                    ElementAt(int.Parse(value)).InnerText;
                            }
                            break;

                        case CellValues.Boolean:
                            switch (value)
                            {
                                case "0":
                                    value = "FALSE";
                                    break;
                                default:
                                    value = "TRUE";
                                    break;
                            }
                            break;
                    }
                }
            }

            return value;
        }

        public static string GetCellValueDateTime(SpreadsheetDocument document, Sheet theSheet, string addressName)
        {
            string value = null;

            WorkbookPart wbPart = document.WorkbookPart;

            var wsPart =
                (WorksheetPart)(wbPart.GetPartById(theSheet.Id));
            Cell theCell = wsPart.Worksheet.Descendants<Cell>().FirstOrDefault(c => c.CellReference == addressName);

            if (theCell != null)
            {
                value = theCell.InnerText;
                try
                {
                    value = DateTime.FromOADate(double.Parse(value)).ToString("MM/dd/yyyy");
                    if (Convert.ToInt32(value.Split('/')[1]) > 12)
                    {
                        value = null;
                    }
                }
                catch (System.Exception)
                {
                    value = null;
                }
            }
            return value;
        }

        public static string GetCellValueDateTimeForErrorFile(SpreadsheetDocument document, Sheet theSheet, string addressName)
        {
            string value = null;

            WorkbookPart wbPart = document.WorkbookPart;

            var wsPart =
                (WorksheetPart)(wbPart.GetPartById(theSheet.Id));
            Cell theCell = wsPart.Worksheet.Descendants<Cell>().FirstOrDefault(c => c.CellReference == addressName);

            if (theCell != null)
            {
                value = theCell.InnerText;
                try
                {
                    value = DateTime.FromOADate(double.Parse(value)).ToString("MM/dd/yyyy");
                }
                catch (System.Exception)
                {
                    value = null;
                }
            }
            return value;
        }
    }
}
