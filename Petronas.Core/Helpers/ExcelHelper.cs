using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using DataValidation = DocumentFormat.OpenXml.Spreadsheet.DataValidation;
using DataValidations = DocumentFormat.OpenXml.Spreadsheet.DataValidations;
using DifferentialFormats = DocumentFormat.OpenXml.Spreadsheet.DifferentialFormats;
using ProtectedRanges = DocumentFormat.OpenXml.Spreadsheet.ProtectedRanges;
using WorkbookProperties = DocumentFormat.OpenXml.Spreadsheet.WorkbookProperties;
using X14 = DocumentFormat.OpenXml.Office2010.Excel;

namespace Petronas.Core.Helpers
{
    public class ExcelHelper
    {
        private static List<string> AITLetters = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", " " };
        private static List<string> MasterData = new List<string>() { "WorkUnit", "Department", "SCEBarrier", "ActionPriority", "HazardDescription", "Discipline", "SCECode", "ReferenceDocument", "RiskCategory" };
        private const string MAX_CELL_VALUE = "100000";
        public static readonly List<string> ExcelColumns =
            new List<string>() {"A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N",
                "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};
        #region Out of date code _ Will be removed after all module apply the new method

        public static void UpdateExcel(MemoryStream stream, string sheetName, Action<SheetData> createContentCallBack)
        {
            using (var spreadSheet = SpreadsheetDocument.Open(stream, true))
            {

                // Add a new worksheet.
                WorksheetPart newWorksheetPart = spreadSheet.WorkbookPart.AddNewPart<WorksheetPart>();
                newWorksheetPart.Worksheet = new Worksheet(new SheetData());
                newWorksheetPart.Worksheet.Save();
                var sheetData = newWorksheetPart.Worksheet.GetFirstChild<SheetData>();

                // Creates the text over each column.
                createContentCallBack(sheetData);
                Sheets sheets = spreadSheet.WorkbookPart.Workbook.GetFirstChild<Sheets>();
                uint sheetId = 1;
                if (sheets.Elements<Sheet>().Count() > 0)
                {
                    sheetId = sheets.Elements<Sheet>().Select(s => s.SheetId.Value).Max() + 1;
                }
                string relationshipId = spreadSheet.WorkbookPart.GetIdOfPart(newWorksheetPart);
                sheets.AppendChild(new Sheet
                {
                    Id = relationshipId,
                    SheetId = sheetId,
                    Name = sheetName
                });
                spreadSheet.WorkbookPart.Workbook.Save();
            }
        }

        public static void CreateExcel(MemoryStream stream, string sheetName, Action<SheetData> createContentCallBack)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                spreadSheet.AddWorkbookPart();
                spreadSheet.WorkbookPart.Workbook = new Workbook();

                spreadSheet.WorkbookPart.Workbook.Append(new BookViews(new WorkbookView()));

                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();
                workbookStylesPart.Stylesheet = CreateStyleSheet();
                workbookStylesPart.Stylesheet.Save();

                var newWorksheetPart = spreadSheet.WorkbookPart.AddNewPart<WorksheetPart>();
                spreadSheet.WorkbookPart.WorksheetParts.First().Worksheet = new Worksheet();

                spreadSheet.WorkbookPart.WorksheetParts.First().Worksheet.AppendChild(new SheetData());

                var worksheet = newWorksheetPart.Worksheet;
                var sheetData = worksheet.GetFirstChild<SheetData>();

                // Creates the text over each column.
                createContentCallBack(sheetData);

                newWorksheetPart.Worksheet.Save();

                spreadSheet.WorkbookPart.Workbook.AppendChild(new Sheets());
                spreadSheet.WorkbookPart.Workbook.GetFirstChild<Sheets>()
                           .AppendChild(new Sheet
                           {
                               Id =
                                   spreadSheet
                                   .WorkbookPart
                                   .GetIdOfPart(
                                       spreadSheet
                                           .WorkbookPart
                                           .WorksheetParts
                                           .First()),
                               SheetId = 1,
                               Name = sheetName
                           });

                spreadSheet.WorkbookPart.Workbook.Save();
            }
        }

        public static void ExportToExcelWithSheetsWithCellReference<T1>(List<T1> data, MemoryStream stream, string sheetName, Dictionary<string, string> columnHeaders1, Columns columns1, bool isWrapText = false)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookpart = spreadSheet.AddWorkbookPart();
                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();

                workbookStylesPart.Stylesheet = CreateStyleSheet(isWrapText);
                workbookStylesPart.Stylesheet.Save();

                var worksheetPart1 = workbookpart.AddNewPart<WorksheetPart>("rId1");
                GenerateWorksheetContentWithCellReference(worksheetPart1, data, columnHeaders1, columns1, true);

                var workbook1 = new Workbook();
                workbook1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                var fileVersion1 = new FileVersion() { ApplicationName = "xl", LastEdited = "5", LowestEdited = "4", BuildVersion = "9302" };
                var workbookProperties1 = new WorkbookProperties() { FilterPrivacy = true, DefaultThemeVersion = (UInt32Value)124226U };

                var bookViews1 = new BookViews();
                var workbookView1 = new WorkbookView() { XWindow = 240, YWindow = 105, WindowWidth = (UInt32Value)14805U, WindowHeight = (UInt32Value)8010U, ActiveTab = (UInt32Value)0U };

                bookViews1.Append(workbookView1);

                var sheets1 = new Sheets();
                var sheet1 = new Sheet() { Name = sheetName, SheetId = (UInt32Value)1U, Id = "rId1" };

                sheets1.Append(sheet1);
                var calculationProperties1 = new CalculationProperties() { CalculationId = (UInt32Value)122211U };

                workbook1.Append(fileVersion1);
                workbook1.Append(workbookProperties1);
                workbook1.Append(bookViews1);
                workbook1.Append(sheets1);
                workbook1.Append(calculationProperties1);

                workbookpart.Workbook = workbook1;
                workbookpart.Workbook.Save();
            }
        }

        public static void ExportToExcel<T>(List<T> data, MemoryStream stream, string sheetName,
            Dictionary<string, string> columns, bool isExportEE = false)
        {
            if (isExportEE)
            {
                UpdateExcel(stream, sheetName, (sheetData) =>
                {
                    AddHeaderRow(sheetData, columns.Select(x => x.Value).ToList());
                    AddRows(data, columns.Select(x => x.Key).ToList(), sheetData);
                });
            }
            else
            {
                CreateExcel(stream, sheetName, (sheetData) =>
                {
                    AddHeaderRow(sheetData, columns.Select(x => x.Value).ToList());
                    AddRows(data, columns.Select(x => x.Key).ToList(), sheetData);
                });
            }
        }

        private static void AddRows<T>(List<T> data, List<string> columns, SheetData sheetData)
        {
            foreach (var dataMember in data)
            {
                var typeOfData = dataMember.GetType();
                var row = new Row();
                foreach (string column in columns)
                {
                    var property = typeOfData.GetProperty(column);
                    var columnValue = property.GetValue(dataMember, null);
                    if (column.Equals("ErrorMessage"))
                    {
                        Cell cell1 = new Cell() { StyleIndex = (UInt32Value)2U, DataType = CellValues.String };
                        cell1.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                        row.AppendChild(cell1);
                    }
                    else
                    {
                        var cell = new Cell { DataType = CellValues.String };
                        cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                        row.AppendChild(cell);
                    }
                }

                sheetData.AppendChild(row);
            }
        }

        private static void AddHeaderRow(SheetData sheetData, List<string> columns)
        {
            var headerRow = new Row();
            foreach (string c in columns)
            {
                var cell = new Cell
                {
                    DataType = CellValues.String,
                    CellValue = new CellValue(c),
                    StyleIndex = (UInt32Value)1U
                };
                headerRow.AppendChild(cell);
            }

            sheetData.AppendChild(headerRow);
        }

        public static void ExportToExcelWithThreeSheets<T1, T2, T3>(List<T1> data, List<T2> data2, List<T3> data3, MemoryStream stream, string sheetName, string sheetName2, string sheetName3,
             Dictionary<string, string> columnHeaders1, Dictionary<string, string> columnHeaders2, Dictionary<string, string> columnHeaders3, Columns columns1, Columns columns2, Columns columns3)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookpart = spreadSheet.AddWorkbookPart();
                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();

                workbookStylesPart.Stylesheet = CreateStyleSheet();
                workbookStylesPart.Stylesheet.Save();

                var worksheetPart1 = workbookpart.AddNewPart<WorksheetPart>("rId1");
                GenerateWorksheetContent(worksheetPart1, data, columnHeaders1, columns1);

                var worksheetPart2 = workbookpart.AddNewPart<WorksheetPart>("rId2");
                GenerateWorksheetContent(worksheetPart2, data2, columnHeaders2, columns2);

                var worksheetPart3 = workbookpart.AddNewPart<WorksheetPart>("rId3");
                GenerateWorksheetContent(worksheetPart3, data3, columnHeaders3, columns3);

                var workbook1 = new Workbook();
                workbook1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                var fileVersion1 = new FileVersion() { ApplicationName = "xl", LastEdited = "5", LowestEdited = "4", BuildVersion = "9302" };
                var workbookProperties1 = new WorkbookProperties() { FilterPrivacy = true, DefaultThemeVersion = (UInt32Value)124226U };

                var bookViews1 = new BookViews();
                var workbookView1 = new WorkbookView() { XWindow = 240, YWindow = 105, WindowWidth = (UInt32Value)14805U, WindowHeight = (UInt32Value)8010U, ActiveTab = (UInt32Value)0U };

                bookViews1.Append(workbookView1);

                var sheets1 = new Sheets();
                var sheet1 = new Sheet() { Name = sheetName, SheetId = (UInt32Value)1U, Id = "rId1" };
                var sheet2 = new Sheet() { Name = sheetName2, SheetId = (UInt32Value)2U, Id = "rId2" };
                var sheet3 = new Sheet() { Name = sheetName3, SheetId = (UInt32Value)3U, Id = "rId3" };

                sheets1.Append(sheet1);
                sheets1.Append(sheet2);
                sheets1.Append(sheet3);
                var calculationProperties1 = new CalculationProperties() { CalculationId = (UInt32Value)122211U };

                workbook1.Append(fileVersion1);
                workbook1.Append(workbookProperties1);
                workbook1.Append(bookViews1);
                workbook1.Append(sheets1);
                workbook1.Append(calculationProperties1);

                workbookpart.Workbook = workbook1;
                workbookpart.Workbook.Save();
            }
        }

        #region AIT
        public static void ExportToExcelWithTwoSheetsWithCellReference<T1, T2>(List<T1> data, List<T2> data2, MemoryStream stream, string sheetName, string sheetName2,
            Dictionary<string, string> columnHeaders1, Dictionary<string, string> columnHeaders2, Columns columns1, Columns columns2, bool isWrapText = false)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookpart = spreadSheet.AddWorkbookPart();
                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();

                workbookStylesPart.Stylesheet = CreateStyleSheet(isWrapText);
                workbookStylesPart.Stylesheet.Save();

                var worksheetPart1 = workbookpart.AddNewPart<WorksheetPart>("rId1");
                GenerateWorksheetContentWithCellReference(worksheetPart1, data, columnHeaders1, columns1, true);

                var worksheetPart2 = workbookpart.AddNewPart<WorksheetPart>("rId2");
                GenerateWorksheetContentWithCellReference(worksheetPart2, data2, columnHeaders2, columns2, false);

                var workbook1 = new Workbook();
                workbook1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                var fileVersion1 = new FileVersion() { ApplicationName = "xl", LastEdited = "5", LowestEdited = "4", BuildVersion = "9302" };
                var workbookProperties1 = new WorkbookProperties() { FilterPrivacy = true, DefaultThemeVersion = (UInt32Value)124226U };

                var bookViews1 = new BookViews();
                var workbookView1 = new WorkbookView() { XWindow = 240, YWindow = 105, WindowWidth = (UInt32Value)14805U, WindowHeight = (UInt32Value)8010U, ActiveTab = (UInt32Value)0U };

                bookViews1.Append(workbookView1);

                var sheets1 = new Sheets();
                var sheet1 = new Sheet() { Name = sheetName, SheetId = (UInt32Value)1U, Id = "rId1" };
                var sheet2 = new Sheet() { Name = sheetName2, SheetId = (UInt32Value)2U, Id = "rId2" };

                sheets1.Append(sheet1);
                sheets1.Append(sheet2);
                var calculationProperties1 = new CalculationProperties() { CalculationId = (UInt32Value)122211U };

                workbook1.Append(fileVersion1);
                workbook1.Append(workbookProperties1);
                workbook1.Append(bookViews1);
                workbook1.Append(sheets1);
                workbook1.Append(calculationProperties1);

                workbookpart.Workbook = workbook1;
                workbookpart.Workbook.Save();
            }
        }

        private static void GenerateWorksheetContentWithCellReference<T>(WorksheetPart worksheetPart1, List<T> data, Dictionary<string, string> columnHeaders, Columns columns, bool style)
        {
            var worksheet1 = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet1.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet1.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            var sheetData1 = new SheetData();

            // Create header to set colour back ground
            var row1 = new Row();
            foreach (var c in columnHeaders.Select(x => x.Value).ToList())
            {
                var cell1 = new Cell() { StyleIndex = (UInt32Value)1U, DataType = CellValues.String };
                cell1.AppendChild(new CellValue { Text = c ?? string.Empty });
                row1.AppendChild(cell1);
            }
            sheetData1.AppendChild(row1);

            //Create row data
            AddExcelRows(data, columnHeaders.Select(x => x.Key).ToList(), sheetData1, style);

            var sheetFormatPr = new SheetFormatProperties
            {
                DefaultRowHeight = 15D,
                DefaultColumnWidth = 60D,
                DyDescent = 0.25D
            };
            worksheet1.AppendChild(sheetFormatPr);

            worksheet1.Append(columns);
            worksheet1.Append(sheetData1);

            var cells = worksheet1.Descendants<Cell>().ToList();
            var numberColums = columns.ChildElements.Count;
            for (int i = 0; i < cells.Count; i++)
            {
                var x = i % numberColums;
                var y = i / numberColums;
                cells[i].CellReference = ExcelColumns[x] + (y + 1);
            }

            worksheetPart1.Worksheet = worksheet1;
            worksheetPart1.Worksheet.Save();
        }

        private static void AddExcelRows<T>(List<T> data, List<string> columns, SheetData sheetData, bool style)
        {
            foreach (var dataMember in data)
            {
                var typeOfData = dataMember.GetType();

                var row = new Row();
                for (int i = 0; i < columns.Count; i++)
                {

                    var property = typeOfData.GetProperty(columns[i]);
                    var columnValue = property.GetValue(dataMember, null);
                    if (columns[i].Equals("ErrorMessage"))
                    {
                        Cell cell1 = new Cell() { StyleIndex = (UInt32Value)2U, DataType = CellValues.String };
                        cell1.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                        row.AppendChild(cell1);
                    }
                    else
                    {
                        if (style)
                        {
                            if (i == 0)
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)3U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                            else
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)5U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                        }
                        else
                        {
                            if (i == 0 || i == 1)
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)3U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                            else
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)5U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                        }
                    }
                }

                sheetData.AppendChild(row);
            }
        }


        private static DataValidation SetMasterDataValidator(string sheetName, string cell)
        {

            return new DataValidation()
            {
                Type = DataValidationValues.List,
                AllowBlank = true,
                ShowInputMessage = true,
                ShowErrorMessage = true,
                SequenceOfReferences =
                                        new ListValue<StringValue>() { InnerText = string.Format("{0}2:{0}{1}", cell, MAX_CELL_VALUE) },
                Formula1 = new Formula1(string.Format("='{0}'!$A$2:$A${1}", sheetName, MAX_CELL_VALUE))
            };
        }

        private static void SetValidationForMasterData(Worksheet worksheet, Dictionary<string, string> columnHeaders)
        {
            var listColumn = columnHeaders.Select(x => x.Key);
            var index = 0;
            var isAppend = false;
            var dataValidations = new DataValidations();
            foreach (var item in listColumn)
            {
                if (!MasterData.Contains(item))
                {
                    index++;
                    continue;
                }

                dataValidations.Append(SetMasterDataValidator(item, AITLetters[index].ToString()));
                isAppend = true;
                index++;
            }
            if (isAppend)
                worksheet.Append(dataValidations);
        }
        #endregion

        #region UAUC
        public static void ExportToExcelWithTwoSheets<T1, T2>(List<T1> data, List<T2> data2, MemoryStream stream, string sheetName, string sheetName2,
            Dictionary<string, string> columnHeaders1, Dictionary<string, string> columnHeaders2, Columns columns1, Columns columns2, bool isWrapText = false)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookpart = spreadSheet.AddWorkbookPart();
                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();

                workbookStylesPart.Stylesheet = CreateStyleSheet(isWrapText);
                workbookStylesPart.Stylesheet.Save();

                var worksheetPart1 = workbookpart.AddNewPart<WorksheetPart>("rId1");
                GenerateWorksheetContentUAUC(worksheetPart1, data, columnHeaders1, columns1, true);

                var worksheetPart2 = workbookpart.AddNewPart<WorksheetPart>("rId2");
                GenerateWorksheetContentUAUC(worksheetPart2, data2, columnHeaders2, columns2, false);

                var workbook1 = new Workbook();
                workbook1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                var fileVersion1 = new FileVersion() { ApplicationName = "xl", LastEdited = "5", LowestEdited = "4", BuildVersion = "9302" };
                var workbookProperties1 = new WorkbookProperties() { FilterPrivacy = true, DefaultThemeVersion = (UInt32Value)124226U };

                var bookViews1 = new BookViews();
                var workbookView1 = new WorkbookView() { XWindow = 240, YWindow = 105, WindowWidth = (UInt32Value)14805U, WindowHeight = (UInt32Value)8010U, ActiveTab = (UInt32Value)0U };

                bookViews1.Append(workbookView1);

                var sheets1 = new Sheets();
                var sheet1 = new Sheet() { Name = sheetName, SheetId = (UInt32Value)1U, Id = "rId1" };
                var sheet2 = new Sheet() { Name = sheetName2, SheetId = (UInt32Value)2U, Id = "rId2" };

                sheets1.Append(sheet1);
                sheets1.Append(sheet2);
                var calculationProperties1 = new CalculationProperties() { CalculationId = (UInt32Value)122211U };

                workbook1.Append(fileVersion1);
                workbook1.Append(workbookProperties1);
                workbook1.Append(bookViews1);
                workbook1.Append(sheets1);
                workbook1.Append(calculationProperties1);

                workbookpart.Workbook = workbook1;
                workbookpart.Workbook.Save();
            }
        }

        private static void GenerateWorksheetContentUAUC<T>(WorksheetPart worksheetPart1, List<T> data, Dictionary<string, string> columnHeaders, Columns columns, bool style)
        {
            var worksheet1 = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet1.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet1.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            var sheetData1 = new SheetData();

            // Create header to set colour back ground
            var row1 = new Row();
            foreach (var c in columnHeaders.Select(x => x.Value).ToList())
            {
                var cell1 = new Cell() { StyleIndex = (UInt32Value)1U, DataType = CellValues.String };
                cell1.AppendChild(new CellValue { Text = c ?? string.Empty });
                row1.AppendChild(cell1);
            }
            sheetData1.AppendChild(row1);

            //Create row data
            AddRowsUAUC(data, columnHeaders.Select(x => x.Key).ToList(), sheetData1, style);

            var sheetFormatPr = new SheetFormatProperties
            {
                DefaultRowHeight = 15D,
                DefaultColumnWidth = 60D,
                DyDescent = 0.25D
            };
            worksheet1.AppendChild(sheetFormatPr);

            worksheet1.Append(columns);
            worksheet1.Append(sheetData1);

            worksheetPart1.Worksheet = worksheet1;
            worksheetPart1.Worksheet.Save();
        }

        private static void AddRowsUAUC<T>(List<T> data, List<string> columns, SheetData sheetData, bool style)
        {
            foreach (var dataMember in data)
            {
                var typeOfData = dataMember.GetType();

                var row = new Row();
                for (int i = 0; i < columns.Count; i++)
                {

                    var property = typeOfData.GetProperty(columns[i]);
                    var columnValue = property.GetValue(dataMember, null);
                    if (columns[i].Equals("ErrorMessage"))
                    {
                        Cell cell1 = new Cell() { StyleIndex = (UInt32Value)2U, DataType = CellValues.String };
                        cell1.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                        row.AppendChild(cell1);
                    }
                    else
                    {
                        if (style)
                        {
                            if (i == 0)
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)3U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                            else
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)5U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                        }
                        else
                        {
                            if (i == 0 || i == 1)
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)3U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                            else
                            {
                                var cell = new Cell { StyleIndex = (UInt32Value)5U, DataType = CellValues.String };
                                cell.AppendChild(new CellValue { Text = columnValue != null ? columnValue.ToString() : string.Empty });
                                row.AppendChild(cell);
                            }
                        }
                    }
                }

                sheetData.AppendChild(row);
            }
        }

        #endregion

        private static void GenerateWorksheetContent<T>(WorksheetPart worksheetPart1, List<T> data, Dictionary<string, string> columnHeaders, Columns columns)
        {
            var worksheet1 = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet1.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet1.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            var sheetData1 = new SheetData();

            // Create header to set colour back ground
            var row1 = new Row();
            foreach (var c in columnHeaders.Select(x => x.Value).ToList())
            {
                var cell1 = new Cell() { StyleIndex = (UInt32Value)1U, DataType = CellValues.String };
                cell1.AppendChild(new CellValue { Text = c ?? string.Empty });
                row1.AppendChild(cell1);
            }
            sheetData1.AppendChild(row1);

            //Create row data
            AddRows(data, columnHeaders.Select(x => x.Key).ToList(), sheetData1);

            worksheet1.Append(columns);
            worksheet1.Append(sheetData1);

            worksheetPart1.Worksheet = worksheet1;
            worksheetPart1.Worksheet.Save();
        }

        #endregion

        #region INIR ExportToExcel

        public static void INIRExportToExcel<T>(MemoryStream stream, List<T> list, Dictionary<string, string> columns, string sheetName)
        {
            using (SpreadsheetDocument excelDoc = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                CreateExcelParts(excelDoc, list, columns, sheetName);
            }
        }

        static void CreateExcelParts<T>(SpreadsheetDocument spreadsheetDoc, List<T> list, Dictionary<string, string> columns, string sheetName)
        {
            WorkbookPart workbookPart = spreadsheetDoc.AddWorkbookPart();
            CreateWorkbookPart(workbookPart, sheetName);

            const int workBookPartCount = 1;

            var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>("rId" + (workBookPartCount));
            CreateWorkbookStylesPart(workbookStylesPart);

            workbookPart.AddNewPart<WorksheetPart>("rId" + (101));
            CreateWorksheetPart(workbookPart.WorksheetParts.ElementAt(0), list, columns);


            workbookPart.Workbook.Save();
        }

        static void CreateWorksheetPart<T>(WorksheetPart worksheetPart, List<T> list, Dictionary<string, string> columns)
        {
            Worksheet worksheet = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");


            SheetViews sheetViews = new SheetViews();
            SheetView sheetView = new SheetView() { WorkbookViewId = (UInt32Value)0U };
            Selection selection = new Selection() { ActiveCell = "A1" };
            sheetView.Append(selection);
            sheetViews.Append(sheetView);

            PageMargins pageMargins = new PageMargins()
            {
                Left = 0.7D,
                Right = 0.7D,
                Top = 0.75D,
                Bottom = 0.75D,
                Header = 0.3D,
                Footer = 0.3D
            };

            SheetFormatProperties sheetFormatPr = new SheetFormatProperties()
            {
                DefaultRowHeight = 15D,
                DyDescent = 0.25D
            };

            SheetData sheetData = new SheetData();

            UInt32Value rowIndex = 1U;

            Row row1 = new Row()
            {
                RowIndex = rowIndex++,
                Spans = new ListValue<StringValue>() { InnerText = "1:3" },
                DyDescent = 0.25D
            };

            for (int columnIndex = 0; columnIndex < columns.Count; columnIndex++)
            {
                var columnValues = columns.Select(x => x.Value).ToList();
                Cell cell = new Cell() { CellReference = ColumnCaption.Instance.Get((Convert.ToInt32((UInt32)rowIndex) - 2), columnIndex), DataType = CellValues.String, StyleIndex = (UInt32Value)2U };
                CellValue cellValue = new CellValue();
                cellValue.Text = FormatCode(columnValues[columnIndex]);
                cell.Append(cellValue);

                row1.Append(cell);
            }
            sheetData.Append(row1);

            for (int rIndex = 0; rIndex < list.Count; rIndex++)
            {
                Row row = new Row()
                {
                    RowIndex = rowIndex++,
                    Spans = new ListValue<StringValue>() { InnerText = "1:3" },
                    DyDescent = 0.25D
                };
                var typeOfData = list[rIndex].GetType();
                for (int cIndex = 0; cIndex < columns.Count; cIndex++)
                {
                    var columnKeys = columns.Select(x => x.Key).ToList();
                    var property = typeOfData.GetProperty(columnKeys[cIndex]);
                    var columnValue = property.GetValue(list[rIndex], null);
                    Cell cell = new Cell() { CellReference = ColumnCaption.Instance.Get((Convert.ToInt32((UInt32)rowIndex) - 2), cIndex), DataType = CellValues.String };

                    CellValue cellValue = new CellValue();
                    cellValue.Text = columnValue != null ? columnValue.ToString() : string.Empty;
                    cell.Append(cellValue);

                    row.Append(cell);
                }
                sheetData.Append(row);
            }

            worksheet.Append(sheetViews);
            worksheet.Append(sheetFormatPr);
            worksheet.Append(sheetData);
            worksheet.Append(pageMargins);
            worksheetPart.Worksheet = worksheet;
        }

        static void CreateWorkbookStylesPart(WorkbookStylesPart workbookStylesPart)
        {
            Stylesheet stylesheet1 = new Stylesheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            stylesheet1.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            stylesheet1.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            Fonts fonts1 = new Fonts() { Count = (UInt32Value)1U, KnownFonts = true };

            Font font1 = new Font();
            FontSize fontSize1 = new FontSize() { Val = 11D };
            Color color1 = new Color() { Theme = (UInt32Value)1U };
            FontName fontName1 = new FontName() { Val = "Calibri" };
            FontFamilyNumbering fontFamilyNumbering1 = new FontFamilyNumbering() { Val = 2 };
            FontScheme fontScheme1 = new FontScheme() { Val = FontSchemeValues.Minor };

            font1.Append(fontSize1);
            font1.Append(color1);
            font1.Append(fontName1);
            font1.Append(fontFamilyNumbering1);
            font1.Append(fontScheme1);

            fonts1.Append(font1);

            Fills fills1 = new Fills() { Count = (UInt32Value)5U };

            // FillId = 0
            Fill fill1 = new Fill();
            PatternFill patternFill1 = new PatternFill() { PatternType = PatternValues.None };
            fill1.Append(patternFill1);

            // FillId = 1
            Fill fill2 = new Fill();
            PatternFill patternFill2 = new PatternFill() { PatternType = PatternValues.Gray125 };
            fill2.Append(patternFill2);

            // FillId = 2,RED
            Fill fill3 = new Fill();
            PatternFill patternFill3 = new PatternFill() { PatternType = PatternValues.Solid };
            ForegroundColor foregroundColor1 = new ForegroundColor() { Rgb = "FFFF0000" };
            BackgroundColor backgroundColor1 = new BackgroundColor() { Indexed = (UInt32Value)64U };
            patternFill3.Append(foregroundColor1);
            patternFill3.Append(backgroundColor1);
            fill3.Append(patternFill3);

            // FillId = 3,Light Green
            Fill fill4 = new Fill();
            PatternFill patternFill4 = new PatternFill() { PatternType = PatternValues.Solid };
            ForegroundColor foregroundColor2 = new ForegroundColor() { Rgb = "92D050" };
            BackgroundColor backgroundColor2 = new BackgroundColor() { Indexed = (UInt32Value)64U };
            patternFill4.Append(foregroundColor2);
            patternFill4.Append(backgroundColor2);
            fill4.Append(patternFill4);

            // FillId = 4,YELLO
            Fill fill5 = new Fill();
            PatternFill patternFill5 = new PatternFill() { PatternType = PatternValues.Solid };
            ForegroundColor foregroundColor3 = new ForegroundColor() { Rgb = "FFFFFF00" };
            BackgroundColor backgroundColor3 = new BackgroundColor() { Indexed = (UInt32Value)64U };
            patternFill5.Append(foregroundColor3);
            patternFill5.Append(backgroundColor3);
            fill5.Append(patternFill5);

            fills1.Append(fill1);
            fills1.Append(fill2);
            fills1.Append(fill3);
            fills1.Append(fill4);
            fills1.Append(fill5);

            Borders borders1 = new Borders() { Count = (UInt32Value)1U };

            Border border1 = new Border();
            LeftBorder leftBorder1 = new LeftBorder();
            RightBorder rightBorder1 = new RightBorder();
            TopBorder topBorder1 = new TopBorder();
            BottomBorder bottomBorder1 = new BottomBorder();
            DiagonalBorder diagonalBorder1 = new DiagonalBorder();

            border1.Append(leftBorder1);
            border1.Append(rightBorder1);
            border1.Append(topBorder1);
            border1.Append(bottomBorder1);
            border1.Append(diagonalBorder1);

            borders1.Append(border1);

            CellStyleFormats cellStyleFormats1 = new CellStyleFormats() { Count = (UInt32Value)1U };
            CellFormat cellFormat1 = new CellFormat() { NumberFormatId = (UInt32Value)0U, FontId = (UInt32Value)0U, FillId = (UInt32Value)0U, BorderId = (UInt32Value)0U };

            cellStyleFormats1.Append(cellFormat1);

            CellFormats cellFormats1 = new CellFormats() { Count = (UInt32Value)4U };
            CellFormat cellFormat2 = new CellFormat() { NumberFormatId = (UInt32Value)0U, FontId = (UInt32Value)0U, FillId = (UInt32Value)0U, BorderId = (UInt32Value)0U, FormatId = (UInt32Value)0U };
            CellFormat cellFormat3 = new CellFormat() { NumberFormatId = (UInt32Value)0U, FontId = (UInt32Value)0U, FillId = (UInt32Value)2U, BorderId = (UInt32Value)0U, FormatId = (UInt32Value)0U, ApplyFill = true };
            CellFormat cellFormat4 = new CellFormat() { NumberFormatId = (UInt32Value)0U, FontId = (UInt32Value)0U, FillId = (UInt32Value)3U, BorderId = (UInt32Value)0U, FormatId = (UInt32Value)0U, ApplyFill = true };
            CellFormat cellFormat5 = new CellFormat() { NumberFormatId = (UInt32Value)0U, FontId = (UInt32Value)0U, FillId = (UInt32Value)4U, BorderId = (UInt32Value)0U, FormatId = (UInt32Value)0U, ApplyFill = true };

            cellFormats1.Append(cellFormat2);
            cellFormats1.Append(cellFormat3);
            cellFormats1.Append(cellFormat4);
            cellFormats1.Append(cellFormat5);

            CellStyles cellStyles1 = new CellStyles() { Count = (UInt32Value)1U };
            CellStyle cellStyle1 = new CellStyle() { Name = "Normal", FormatId = (UInt32Value)0U, BuiltinId = (UInt32Value)0U };

            cellStyles1.Append(cellStyle1);
            DifferentialFormats differentialFormats1 = new DifferentialFormats() { Count = (UInt32Value)0U };
            TableStyles tableStyles1 = new TableStyles() { Count = (UInt32Value)0U, DefaultTableStyle = "TableStyleMedium2", DefaultPivotStyle = "PivotStyleMedium9" };

            StylesheetExtensionList stylesheetExtensionList1 = new StylesheetExtensionList();

            StylesheetExtension stylesheetExtension1 = new StylesheetExtension() { Uri = "{EB79DEF2-80B8-43e5-95BD-54CBDDF9020C}" };
            stylesheetExtension1.AddNamespaceDeclaration("x14", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/main");
            X14.SlicerStyles slicerStyles1 = new X14.SlicerStyles() { DefaultSlicerStyle = "SlicerStyleLight1" };

            stylesheetExtension1.Append(slicerStyles1);

            stylesheetExtensionList1.Append(stylesheetExtension1);

            stylesheet1.Append(fonts1);
            stylesheet1.Append(fills1);
            stylesheet1.Append(borders1);
            stylesheet1.Append(cellStyleFormats1);
            stylesheet1.Append(cellFormats1);
            stylesheet1.Append(cellStyles1);
            stylesheet1.Append(differentialFormats1);
            stylesheet1.Append(tableStyles1);
            stylesheet1.Append(stylesheetExtensionList1);

            workbookStylesPart.Stylesheet = stylesheet1;
        }

        static void CreateWorkbookPart(WorkbookPart workbookPart, string sheetName)
        {
            Workbook workbook = new Workbook();
            Sheets sheets = new Sheets();

            Sheet sheet = new Sheet()
            {
                Name = sheetName,
                SheetId = Convert.ToUInt32(101),
                Id = "rId" + (101).ToString()
            };
            sheets.Append(sheet);

            CalculationProperties calculationProperties = new CalculationProperties()
            {
                CalculationId = (UInt32Value)123456U  // some default Int32Value
            };

            workbook.Append(sheets);
            workbook.Append(calculationProperties);

            workbookPart.Workbook = workbook;
        }

        #endregion

        #region Common Export To Excel

        #region Private Classes

        private class ColumnCaption
        {
            private static readonly string[] Alphabets = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };
            private static ColumnCaption _instance;
            private List<string> _cellHeaders;
            internal static ColumnCaption Instance
            {
                get { return _instance ?? (_instance = new ColumnCaption()); }
            }

            private ColumnCaption()
            {
                InitCollection();
            }

            private void InitCollection()
            {
                _cellHeaders = new List<string>();

                foreach (var sItem in Alphabets)
                    _cellHeaders.Add(sItem);

                foreach (var item in Alphabets)
                    foreach (var sItem in Alphabets)
                        _cellHeaders.Add(item + sItem);
            }

            internal string Get(int rowIndex, int columnIndex)
            {
                return _cellHeaders.ElementAt(columnIndex) + (rowIndex + 1);
            }
        }

        private static class HexColor
        {
            public const string Green = "00A59D";
            public const string LightGreen = "F2FAFA";
            public const string DarkGreen = "01807A";
            public const string White = "FFFFFF";
            public const string Black = "000000";
        }

        #endregion

        #region Public Methods

        public static void ExportToExcel<T>(MemoryStream stream, IEnumerable<T> data, Dictionary<string, string> columns, string sheetName, bool isNotEncode = false, bool isWraptext = false)
        {
            using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                CreateDocument(document, data, columns, sheetName, isNotEncode, isWraptext);
            }
        }

        #endregion

        #region Private Methods

        private static void CreateDocument<T>(SpreadsheetDocument spreadsheetDoc, IEnumerable<T> data, Dictionary<string, string> columns, string sheetName, bool isNotEncode = false, bool isWraptext = false)
        {
            var workbookPart = spreadsheetDoc.AddWorkbookPart();
            workbookPart.Workbook = CreateWorkbook(sheetName);

            var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>("rId1");
            workbookStylesPart.Stylesheet = CreateStyleSheet(isWraptext);

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId" + (101));
            worksheetPart.Worksheet = CreateWorksheet(data, columns, isNotEncode);

            workbookPart.Workbook.Save();
        }

        private static Workbook CreateWorkbook(string sheetName)
        {
            return new Workbook(new Sheets(new Sheet
            {
                Name = sheetName,
                SheetId = Convert.ToUInt32(101),
                Id = "rId" + (101)
            }));
        }

        private static Worksheet CreateWorksheet<T>(IEnumerable<T> data, Dictionary<string, string> columns, bool isNotEncode = false)
        {
            var worksheet = new Worksheet { MCAttributes = new MarkupCompatibilityAttributes { Ignorable = "x14ac" } };
            worksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            var sheetFormatPr = new SheetFormatProperties
            {
                DefaultRowHeight = 15D,
                DefaultColumnWidth = 30D,
                DyDescent = 0.25D
            };

            var sheetData = new SheetData();
            AddHeaderRow(sheetData, columns.Values.ToArray());
            AddDataRows(sheetData, data, columns.Keys.ToArray(), isNotEncode);

            worksheet.AppendChild(sheetFormatPr);
            worksheet.AppendChild(sheetData);
            return worksheet;
        }

        private static void AddHeaderRow(SheetData sheetData, IList<string> columnValues)
        {
            var row = new Row { RowIndex = 1U };

            for (var columnIndex = 0; columnIndex < columnValues.Count; columnIndex++)
            {
                AddCellToRow(row, 1U, columnIndex, columnValues[columnIndex], 1U);
            }
            sheetData.AppendChild(row);
        }

        private static void AddDataRows<T>(SheetData sheetData, IEnumerable<T> data, IList<string> columnKeys, bool isNotEncode = false)
        {
            UInt32Value rowIndex = 2U;
            foreach (T t in data)
            {
                var row = new Row { RowIndex = rowIndex++ };
                var typeOfData = t.GetType();
                for (var columnIndex = 0; columnIndex < columnKeys.Count; columnIndex++)
                {
                    var property = typeOfData.GetProperty(columnKeys[columnIndex]);
                    var cellValue = property.GetValue(t, null);
                    AddCellToRow(row, rowIndex, columnIndex, cellValue != null ? cellValue.ToString() : string.Empty, 2U, isNotEncode);
                }
                sheetData.AppendChild(row);
            }
        }

        private static void AddCellToRow(Row row, UInt32Value rowIndex, int columnIndex, string cellValue, UInt32 styleIndex, bool isNotEncode = false)
        {
            var cell = new Cell
            {
                CellReference = ColumnCaption.Instance.Get((Convert.ToInt32((UInt32)rowIndex) - 2), columnIndex),
                DataType = CellValues.String,
                StyleIndex = styleIndex,
                CellValue = isNotEncode ? new CellValue(cellValue) : new CellValue(FormatCode(cellValue))
            };
            row.AppendChild(cell);
        }

        private static string FormatCode(string sourceString)
        {
            if (sourceString.Contains("<"))
                sourceString = sourceString.Replace("<", "&lt;");

            if (sourceString.Contains(">"))
                sourceString = sourceString.Replace(">", "&gt;");

            return sourceString;
        }

        public static Stylesheet CreateStyleSheet(bool isWraptext = false)
        {
            var styleSheet = new Stylesheet(
                new Fonts(
                    new Font(
                        new FontSize { Val = 11 },
                        new Color { Rgb = new HexBinaryValue(HexColor.Black) },
                        new FontName { Val = "Calibri" }),
                    new Font(
                        new Bold(),
                        new FontSize { Val = 11 },
                        new Color { Rgb = new HexBinaryValue(HexColor.White) },
                        new FontName { Val = "Calibri" })
                    ),
                new Fills(
                    new Fill(new PatternFill { PatternType = PatternValues.None }),
                    new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                    new Fill(new PatternFill
                    {
                        PatternType = PatternValues.Solid,
                        ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue(HexColor.Green) }
                    }),
                    new Fill(new PatternFill
                    {
                        PatternType = PatternValues.Solid,
                        ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue(HexColor.LightGreen) }
                    })
                    ),
                new Borders(
                    new Border(
                        new LeftBorder(),
                        new RightBorder(),
                        new TopBorder(),
                        new BottomBorder(),
                        new DiagonalBorder()),
                    new Border(
                        new LeftBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new RightBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new TopBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new BottomBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new DiagonalBorder())
                    ),
                new CellFormats(
                    new CellFormat { FontId = 0, FillId = 0, BorderId = 0, ApplyNumberFormat = true, NumberFormatId = 49 },
                    new CellFormat
                    {
                        FontId = 1,
                        FillId = 2,
                        BorderId = 1,
                        ApplyFont = true,
                        Alignment = new Alignment
                        {
                            Horizontal = HorizontalAlignmentValues.Left,
                            Vertical = VerticalAlignmentValues.Bottom
                        },
                        ApplyNumberFormat = true,
                        NumberFormatId = 49
                    },
                    new CellFormat
                    {
                        FontId = 0,
                        FillId = 3,
                        BorderId = 1,
                        ApplyFont = true,
                        Alignment = new Alignment
                        {
                            WrapText = isWraptext,
                            Horizontal = HorizontalAlignmentValues.Left,
                            Vertical = VerticalAlignmentValues.Bottom
                        },
                        ApplyNumberFormat = true,
                        NumberFormatId = 49
                    }
                    ,
                     new CellFormat
                     {
                         FontId = 0,
                         FillId = 3,
                         BorderId = 1,
                         ApplyFont = true,
                         Alignment = new Alignment
                         {
                             WrapText = isWraptext,
                             Horizontal = HorizontalAlignmentValues.Left,
                             Vertical = VerticalAlignmentValues.Bottom
                         },
                         ApplyNumberFormat = true,
                         NumberFormatId = 49
                     }
                    ,
                     new CellFormat
                     {
                         FontId = 0,
                         FillId = 3,
                         BorderId = 1,
                         ApplyFont = true,
                         Alignment = new Alignment
                         {
                             WrapText = isWraptext,
                             Horizontal = HorizontalAlignmentValues.Left,
                             Vertical = VerticalAlignmentValues.Bottom
                         },
                         ApplyNumberFormat = true,
                         NumberFormatId = 49
                     }
                    ,
                     new CellFormat
                     {
                         FontId = 0,
                         FillId = 3,
                         BorderId = 1,
                         ApplyFont = true,
                         Alignment = new Alignment
                         {
                             WrapText = isWraptext,
                             Horizontal = HorizontalAlignmentValues.Left,
                             Vertical = VerticalAlignmentValues.Bottom
                         },
                         ApplyNumberFormat = true,
                         NumberFormatId = 49
                     }
                    )
                )
            { MCAttributes = new MarkupCompatibilityAttributes { Ignorable = "x14ac" } };

            styleSheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            styleSheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            return styleSheet;
        }

        #endregion

        #endregion

        #region Plan Helper

        #region Merge Cell
        public static void MergeTwoCells(SpreadsheetDocument document, string sheetName, string cell1Name, string cell2Name)
        {
            Worksheet worksheet = GetWorksheetPartByName(document, sheetName).Worksheet;
            if (worksheet == null || string.IsNullOrEmpty(cell1Name) || string.IsNullOrEmpty(cell2Name))
            {
                return;
            }

            // Verify if the specified cells exist, and if they do not exist, create them.
            CreateSpreadsheetCellIfNotExist(worksheet, cell1Name);
            CreateSpreadsheetCellIfNotExist(worksheet, cell2Name);

            MergeCells mergeCells;
            if (worksheet.Elements<MergeCells>().Count() > 0)
            {
                mergeCells = worksheet.Elements<MergeCells>().First();
            }
            else
            {
                mergeCells = new MergeCells();

                // Insert a MergeCells object into the specified position.
                if (worksheet.Elements<CustomSheetView>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<CustomSheetView>().First());
                }
                else if (worksheet.Elements<DataConsolidate>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<DataConsolidate>().First());
                }
                else if (worksheet.Elements<SortState>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SortState>().First());
                }
                else if (worksheet.Elements<AutoFilter>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<AutoFilter>().First());
                }
                else if (worksheet.Elements<Scenarios>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<Scenarios>().First());
                }
                else if (worksheet.Elements<ProtectedRanges>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<ProtectedRanges>().First());
                }
                else if (worksheet.Elements<SheetProtection>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetProtection>().First());
                }
                else if (worksheet.Elements<SheetCalculationProperties>().Count() > 0)
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetCalculationProperties>().First());
                }
                else
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
                }
            }

            // Create the merged cell and append it to the MergeCells collection.
            MergeCell mergeCell = new MergeCell() { Reference = new StringValue(cell1Name + ":" + cell2Name) };
            mergeCells.Append(mergeCell);

            worksheet.Save();
        }
        // Given a Worksheet and a cell name, verifies that the specified cell exists.
        // If it does not exist, creates a new cell. 
        private static void CreateSpreadsheetCellIfNotExist(Worksheet worksheet, string cellName)
        {
            string columnName = GetColumnName(cellName);
            uint rowIndex = GetRowIndex(cellName);

            IEnumerable<Row> rows = worksheet.Descendants<Row>().Where(r => r.RowIndex.Value == rowIndex);

            // If the Worksheet does not contain the specified row, create the specified row.
            // Create the specified cell in that row, and insert the row into the Worksheet.
            if (rows.Count() == 0)
            {
                Row row = new Row() { RowIndex = new UInt32Value(rowIndex) };
                Cell cell = new Cell() { CellReference = new StringValue(cellName) };
                row.Append(cell);
                worksheet.Descendants<SheetData>().First().Append(row);
                worksheet.Save();
            }
            else
            {
                Row row = rows.First();

                IEnumerable<Cell> cells = row.Elements<Cell>().Where(c => c.CellReference.Value == cellName);

                // If the row does not contain the specified cell, create the specified cell.
                if (cells.Count() == 0)
                {
                    Cell cell = new Cell() { CellReference = new StringValue(cellName) };
                    row.Append(cell);
                    worksheet.Save();
                }
            }
        }

        // Given a cell name, parses the specified cell to get the column name.
        private static string GetColumnName(string cellName)
        {
            // Create a regular expression to match the column name portion of the cell name.
            Regex regex = new Regex("[A-Za-z]+");
            Match match = regex.Match(cellName);

            return match.Value;
        }
        // Given a cell name, parses the specified cell to get the row index.
        private static uint GetRowIndex(string cellName)
        {
            // Create a regular expression to match the row index portion the cell name.
            Regex regex = new Regex(@"\d+");
            Match match = regex.Match(cellName);

            return uint.Parse(match.Value);
        }

        #endregion

        public static void GenerateData(Worksheet worksheet, List<List<string>> dataRows)
        {
            var sheetData = worksheet.GetFirstChild<SheetData>();
            AddRows(dataRows, sheetData);
        }

        private static void AddRows(List<List<string>> dataRows, SheetData sheetData)
        {
            foreach (var dataRow in dataRows)
            {
                var row = new Row();
                foreach (var dataCell in dataRow)
                {
                    var cell = new Cell { DataType = CellValues.String };
                    cell.AppendChild(new CellValue { Text = dataCell != null ? dataCell.ToString() : string.Empty });
                    row.AppendChild(cell);
                }
                sheetData.AppendChild(row);
            }
        }

        public static WorksheetPart GetWorksheetPartByName(SpreadsheetDocument document, string sheetName)
        {
            IEnumerable<Sheet> sheets =
                document.WorkbookPart.Workbook.GetFirstChild<Sheets>().
                    Elements<Sheet>().Where(s => s.Name == sheetName);

            if (sheets.Count() == 0)
            {
                // The specified worksheet does not exist.

                return null;
            }

            string relationshipId = sheets.First().Id.Value;
            WorksheetPart worksheetPart = (WorksheetPart)
                document.WorkbookPart.GetPartById(relationshipId);
            return worksheetPart;

        }

        public static Cell InsertCellInWorksheet(string columnName, uint rowIndex, WorksheetPart worksheetPart)
        {
            Worksheet worksheet = worksheetPart.Worksheet;
            SheetData sheetData = worksheet.GetFirstChild<SheetData>();
            string cellReference = columnName + rowIndex;

            // If the worksheet does not contain a row with the specified row index, insert one.
            Row row;
            if (sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).Count() != 0)
            {
                row = sheetData.Elements<Row>().Where(r => r.RowIndex == rowIndex).First();
            }
            else
            {
                row = new Row() { RowIndex = rowIndex };
                sheetData.Append(row);
            }

            // If there is not a cell with the specified column name, insert one.  
            if (row.Elements<Cell>().Where(c => c.CellReference.Value == columnName + rowIndex).Count() > 0)
            {
                return row.Elements<Cell>().Where(c => c.CellReference.Value == cellReference).First();
            }
            else
            {
                // Cells must be in sequential order according to CellReference. Determine where to insert the new cell.
                Cell refCell = null;
                foreach (Cell cell in row.Elements<Cell>())
                {
                    if (string.Compare(cell.CellReference.Value, cellReference, true) > 0)
                    {
                        refCell = cell;
                        break;
                    }
                }

                Cell newCell = new Cell() { CellReference = cellReference };
                row.InsertBefore(newCell, refCell);

                worksheet.Save();
                return newCell;
            }
        }

        #endregion

        #region Training Helper
        public static void ExportToExcelSheets(List<List<string>> data1, MemoryStream stream, string sheetName1)
        {
            using (var spreadSheet = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookpart = spreadSheet.AddWorkbookPart();
                var workbookStylesPart = spreadSheet.WorkbookPart.AddNewPart<WorkbookStylesPart>();

                workbookStylesPart.Stylesheet = CreateStyleSheetTwoSheets();
                workbookStylesPart.Stylesheet.Save();

                var worksheetPart1 = workbookpart.AddNewPart<WorksheetPart>("rId1");
                GenerateWorksheetContentTwoSheets(worksheetPart1, data1);

                var workbook1 = new Workbook();
                workbook1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
                var fileVersion1 = new FileVersion() { ApplicationName = "xl", LastEdited = "5", LowestEdited = "4", BuildVersion = "9302" };
                var workbookProperties1 = new WorkbookProperties() { FilterPrivacy = true, DefaultThemeVersion = (UInt32Value)124226U };

                var bookViews1 = new BookViews();
                var workbookView1 = new WorkbookView() { XWindow = 240, YWindow = 105, WindowWidth = (UInt32Value)14805U, WindowHeight = (UInt32Value)8010U, ActiveTab = (UInt32Value)0U };

                bookViews1.Append(workbookView1);

                var sheets1 = new Sheets();
                var sheet1 = new Sheet() { Name = sheetName1, SheetId = (UInt32Value)1U, Id = "rId1" };

                sheets1.Append(sheet1);
                var calculationProperties1 = new CalculationProperties() { CalculationId = (UInt32Value)122211U };

                workbook1.Append(fileVersion1);
                workbook1.Append(workbookProperties1);
                workbook1.Append(bookViews1);
                workbook1.Append(sheets1);
                workbook1.Append(calculationProperties1);

                workbookpart.Workbook = workbook1;
                workbookpart.Workbook.Save();
            }
        }

        private static void AddRowsSheets(List<List<string>> data, SheetData sheetData)
        {
            for (int i = 0; i < data.Count; i++)
            {
                var row = new Row();
                if (i == 0)
                {
                    foreach (var cellData in data[i])
                    {
                        var cell = new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(cellData),
                            StyleIndex = (UInt32Value)1U

                        };
                        row.AppendChild(cell);
                    }
                }
                else
                {
                    foreach (var cellData in data[i])
                    {
                        var cell = new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(cellData)

                        };
                        row.AppendChild(cell);
                    }
                }

                sheetData.AppendChild(row);
            }
        }

        private static void GenerateWorksheetContentTwoSheets(WorksheetPart worksheetPart1, List<List<string>> data)
        {
            var worksheet1 = new Worksheet() { MCAttributes = new MarkupCompatibilityAttributes() { Ignorable = "x14ac" } };
            worksheet1.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet1.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet1.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");
            var sheetFormatPr = new SheetFormatProperties
            {
                DefaultRowHeight = 15D,
                DefaultColumnWidth = 15D,
                DyDescent = 0.25D
            };
            var sheetData1 = new SheetData();

            //Create row data
            AddRowsSheets(data, sheetData1);

            worksheet1.AppendChild(sheetFormatPr);
            worksheet1.Append(sheetData1);

            worksheetPart1.Worksheet = worksheet1;
            worksheetPart1.Worksheet.Save();
        }

        private static Stylesheet CreateStyleSheetTwoSheets()
        {
            var styleSheet = new Stylesheet(
                new Fonts(
                    new Font(
                        new FontSize { Val = 11 },
                        new Color { Rgb = new HexBinaryValue(HexColor.Black) },
                        new FontName { Val = "Calibri" }),
                    new Font(
                        new Bold(),
                        new FontSize { Val = 11 },
                        new Color { Rgb = new HexBinaryValue(HexColor.White) },
                        new FontName { Val = "Calibri" })
                    ),
                new Fills(
                    new Fill(new PatternFill { PatternType = PatternValues.None }),
                    new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),
                    new Fill(new PatternFill
                    {
                        PatternType = PatternValues.Solid,
                        ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue(HexColor.Green) }
                    }),
                    new Fill(new PatternFill
                    {
                        PatternType = PatternValues.Solid,
                        ForegroundColor = new ForegroundColor { Rgb = new HexBinaryValue(HexColor.LightGreen) }
                    })
                    ),
                new Borders(
                    new Border(
                        new LeftBorder(),
                        new RightBorder(),
                        new TopBorder(),
                        new BottomBorder(),
                        new DiagonalBorder()),
                    new Border(
                        new LeftBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new RightBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new TopBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new BottomBorder
                        {
                            Style = BorderStyleValues.Thin,
                            Color = new Color { Rgb = new HexBinaryValue(HexColor.DarkGreen) }
                        },
                        new DiagonalBorder())
                    ),
                new CellFormats(
                    new CellFormat { FontId = 0, FillId = 0, BorderId = 0 },
                    new CellFormat
                    {
                        FontId = 1,
                        FillId = 2,
                        BorderId = 1,
                        ApplyFont = true,
                        Alignment = new Alignment
                        {
                            Horizontal = HorizontalAlignmentValues.Center,
                            Vertical = VerticalAlignmentValues.Center
                        }
                    },
                    new CellFormat { FontId = 0, FillId = 3, BorderId = 1, ApplyFont = true }
                    )
                )
            { MCAttributes = new MarkupCompatibilityAttributes { Ignorable = "x14ac" } };

            styleSheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            styleSheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            return styleSheet;
        }
        #endregion

        #region UAUC 2
        public static void ExportToExcel2<T>(MemoryStream stream, IEnumerable<T> data, Dictionary<string, string> columns, string sheetName, bool isNotEncode = false, bool isWraptext = false)
        {
            using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                CreateDocument2(document, data, columns, sheetName, isNotEncode, isWraptext);
            }
        }

        private static void CreateDocument2<T>(SpreadsheetDocument spreadsheetDoc, IEnumerable<T> data, Dictionary<string, string> columns, string sheetName, bool isNotEncode = false, bool isWraptext = false)
        {
            var workbookPart = spreadsheetDoc.AddWorkbookPart();
            workbookPart.Workbook = CreateWorkbook(sheetName);

            var workbookStylesPart = workbookPart.AddNewPart<WorkbookStylesPart>("rId1");
            workbookStylesPart.Stylesheet = CreateStyleSheet(isWraptext);

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>("rId" + (101));
            worksheetPart.Worksheet = CreateWorksheet2(data, columns, isNotEncode);

            workbookPart.Workbook.Save();
        }

        private static Worksheet CreateWorksheet2<T>(IEnumerable<T> data, Dictionary<string, string> columns, bool isNotEncode = false)
        {
            var worksheet = new Worksheet { MCAttributes = new MarkupCompatibilityAttributes { Ignorable = "x14ac" } };
            worksheet.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            worksheet.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            worksheet.AddNamespaceDeclaration("x14ac", "http://schemas.microsoft.com/office/spreadsheetml/2009/9/ac");

            var sheetFormatPr = new SheetFormatProperties
            {
                DefaultRowHeight = 15D,
                DefaultColumnWidth = 30D,
                DyDescent = 0.25D
            };

            var sheetData = new SheetData();
            AddHeaderRow(sheetData, columns.Values.ToArray());
            AddDataRows2(sheetData, data, columns.Keys.ToArray(), isNotEncode);

            worksheet.AppendChild(sheetFormatPr);
            worksheet.AppendChild(sheetData);
            return worksheet;
        }

        private static void AddDataRows2<T>(SheetData sheetData, IEnumerable<T> data, IList<string> columnKeys, bool isNotEncode = false)
        {
            UInt32Value rowIndex = 2U;
            foreach (T t in data)
            {
                var row = new Row { RowIndex = rowIndex++ };
                var typeOfData = t.GetType();
                for (var columnIndex = 0; columnIndex < columnKeys.Count; columnIndex++)
                {
                    if (columnIndex == 0)
                    {
                        var property = typeOfData.GetProperty(columnKeys[columnIndex]);
                        var cellValue = property.GetValue(t, null);
                        AddCellToRow(row, rowIndex, columnIndex, cellValue != null ? cellValue.ToString() : string.Empty, 4U, isNotEncode);
                    }
                    else
                    {
                        var property = typeOfData.GetProperty(columnKeys[columnIndex]);
                        var cellValue = property.GetValue(t, null);
                        AddCellToRow(row, rowIndex, columnIndex, cellValue != null ? cellValue.ToString() : string.Empty, 2U, isNotEncode);
                    }
                }
                sheetData.AppendChild(row);
            }
        }

        #endregion

        #region AssuranceType - QUANGNV8
        public enum DataType
        {
            /// <summary>
            /// enum sub-item header
            /// </summary>
            Boolean,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            Date,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            Error,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            InlineString,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            Number,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            SharedString,

            /// <summary>
            /// enum sub-item header
            /// </summary>
            String
        }

        #region Default style
        private static Stylesheet GenerateStyleSheet()
        {
            return new Stylesheet(
                new Fonts(
                    new Font(                                                               // Index 0 - The default font.
                        new FontSize() { Val = 10 },
                        new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                        new FontName() { Val = "Arial" }),
                    new Font(                                                               // Index 1 - The bold font.
                        new Bold(),
                        new FontSize() { Val = 10 },
                        new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                        new FontName() { Val = "Arial" }),
                    new Font(                                                               // Index 2 - The Italic font.
                        new Italic(),
                        new FontSize() { Val = 10 },
                        new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                        new FontName() { Val = "Arial" }),
                    new Font(                                                               // Index 2 - The Times Roman font. with 16 size
                        new FontSize() { Val = 10 },
                        new Color() { Rgb = new HexBinaryValue() { Value = "000000" } },
                        new FontName() { Val = "Arial" })
                ),
                new Fills(
                    new Fill(                                                           // Index 0 - The default fill.
                        new PatternFill() { PatternType = PatternValues.None }),
                    new Fill(                                                           // Index 1 - The default fill of gray 125 (required)
                        new PatternFill() { PatternType = PatternValues.Gray125 }),
                    new Fill(                                                           // Index 2 - The yellow fill.
                        new PatternFill(
                            new ForegroundColor() { Rgb = new HexBinaryValue() { Value = "FFFFFF00" } }
                        )
                        { PatternType = PatternValues.Solid })
                ),
                new Borders(
                    new Border(                                                         // Index 0 - The default border.
                        new LeftBorder(),
                        new RightBorder(),
                        new TopBorder(),
                        new BottomBorder(),
                        new DiagonalBorder()),
                    new Border(                                                         // Index 1 - Applies a Left, Right, Top, Bottom border to a cell
                        new LeftBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
                        new RightBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
                        new TopBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
                        new BottomBorder(
                            new Color() { Auto = true }
                        )
                        { Style = BorderStyleValues.Thin },
                        new DiagonalBorder())
                ),
                new CellFormats(
                    new CellFormat() { FontId = 0, FillId = 0, BorderId = 0 },                          // Index 0 - The default cell style.  If a cell does not have a style index applied it will use this style combination instead
                    new CellFormat() { FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true },       // Index 1 - Bold 
                    new CellFormat() { FontId = 2, FillId = 0, BorderId = 0, ApplyFont = true },       // Index 2 - Italic
                    new CellFormat() { FontId = 3, FillId = 0, BorderId = 0, ApplyFont = true },       // Index 3 - Times Roman
                    new CellFormat() { FontId = 0, FillId = 2, BorderId = 0, ApplyFill = true },       // Index 4 - Yellow Fill
                    new CellFormat(                                                                   // Index 5 - Alignment
                        new Alignment() { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center }
                    )
                    { FontId = 0, FillId = 0, BorderId = 0, ApplyAlignment = true },
                    new CellFormat() { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true }      // Index 6 - Border
                )
            ); // return
        }
        #endregion

        #region Properties
        /// <summary>
        /// The _date style id.
        /// </summary>
        private static UInt32Value _dateStyleId;

        /// <summary>
        /// The _default style id.
        /// </summary>
        private static UInt32Value _defaultStyleId;

        /// <summary>
        /// The _multiline style id.
        /// </summary>
        private static UInt32Value _multilineStyleId;

        /// <summary>
        /// The id.
        /// </summary>
        private static UInt32Value _curencelId;

        /// <summary>
        /// The _border id.
        /// </summary>
        private static UInt32Value _borderID;

        /// <summary>
        /// The _shared string table part 1.
        /// </summary>
        private static SharedStringTablePart _sharedStringTablePart1;

        #endregion

        #region Functions

        public static Row AddNewRow(Row rowTemplate, DataRow dataRow, int rowIndex)
        {
            Row row = rowTemplate.Clone() as Row;

            row.RowIndex = Convert.ToUInt32(rowIndex);
            int cellIndex = 0;
            foreach (Cell cell in row.Elements<Cell>())
            {
                string cellRef = cell.CellReference;
                cell.CellReference = cellRef.Replace(Convert.ToString(rowTemplate.RowIndex.Value),
                                                     Convert.ToString(rowIndex));

                cell.CellValue = new CellValue(Convert.ToString(dataRow[cellIndex]));
                if (dataRow[cellIndex] != null && dataRow[cellIndex].GetType().Equals(typeof(decimal)))
                {
                    cell.DataType = CellValues.Number;
                }
                else
                {
                    cell.DataType = CellValues.String;
                }

                cellIndex = cellIndex + 1;
            }

            return row;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="worksheet"></param>
        /// <param name="sheet"></param>
        /// <param name="rowTemplate"></param>
        /// <param name="rowIndex"></param>
        /// <returns></returns>
        public static Row CreateRow(Worksheet worksheet, SheetData sheet, Row rowTemplate, int rowIndex)
        {
            Row row = sheet.Elements<Row>().Where(r => r.RowIndex == rowIndex).FirstOrDefault();
            if (row == null)
            {
                row = new Row();

                row.RowIndex = (uint)rowIndex;
                sheet.AppendChild(row);
            }

            return row;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="worksheet"></param>
        /// <param name="row"></param>
        /// <param name="cellTemplate"></param>
        /// <param name="columnIndex"></param>
        /// <param name="rowIndex"></param>
        /// <param name="dataType"></param>
        /// <param name="cellValue"></param>
        /// <returns></returns>
        public static Cell CreateCell(Worksheet worksheet, Row row, Cell cellTemplate, int columnIndex, int rowIndex, DataType dataType, object cellValue)
        {
            var columnName = GetColumnName(columnIndex);
            string cellReference = GetColumnName(columnIndex) + rowIndex;

            Cell cellResult = row.Elements<Cell>().Where(c => c.CellReference.Value == columnName + rowIndex).FirstOrDefault();
            if (cellResult != null)
            {
                cellResult.Remove();
                worksheet.Save();
            }

            cellResult = cellTemplate.Clone() as Cell;
            cellResult.CellReference = cellReference;
            UpdateCell(cellResult, cellValue, dataType);
            row.AppendChild(cellResult);

            return cellResult;
        }

        /// <summary>
        /// Update Cell value
        /// </summary>
        /// <param name="worksheet">
        /// Worksheet worksheet
        /// </param>
        /// <param name="text">
        /// New Value
        /// </param>
        /// <param name="rowIndex">
        /// uint rowIndex
        /// </param>
        /// <param name="columnName">
        /// string columnName
        /// </param>
        public static void CreateCellFomular(Worksheet worksheet, Row row, Cell cellTemplate, int columnIndex, int rowIndex, string fomularCaculate)
        {
            var columnName = GetColumnName(columnIndex);
            string cellReference = GetColumnName(columnIndex) + rowIndex;

            Cell cellResult = row.Elements<Cell>().Where(c => c.CellReference.Value == columnName + rowIndex).FirstOrDefault();
            if (cellResult != null)
            {
                cellResult.Remove();
                worksheet.Save();
            }

            cellResult = cellTemplate.Clone() as Cell;
            cellResult.CellReference = cellReference;
            cellResult.CellValue = null;
            cellResult.CellFormula = new CellFormula(fomularCaculate);
            cellResult.DataType = CellValues.Number;

            row.AppendChild(cellResult);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="cell"></param>
        /// <param name="value"></param>
        /// <param name="dataType"></param>
        public static void UpdateCell(Cell cell, object value, DataType dataType)
        {
            if (cell != null)
            {
                if (!string.IsNullOrEmpty(Convert.ToString(value)))
                {
                    cell.CellValue = new CellValue();
                    cell.CellValue.Text = Convert.ToString(value);
                }
                else
                {
                    cell.CellValue = null;
                }
                switch (dataType)
                {
                    case DataType.Boolean:
                        cell.DataType = new EnumValue<CellValues>(CellValues.Boolean);
                        break;
                    case DataType.Date:
                        cell.DataType = new EnumValue<CellValues>(CellValues.Date);
                        break;
                    case DataType.Error:
                        cell.DataType = new EnumValue<CellValues>(CellValues.Error);
                        break;
                    case DataType.InlineString:
                        cell.DataType = new EnumValue<CellValues>(CellValues.InlineString);
                        break;
                    case DataType.Number:
                        cell.DataType = new EnumValue<CellValues>(CellValues.Number);
                        break;
                    case DataType.SharedString:
                        cell.DataType = new EnumValue<CellValues>(CellValues.SharedString);
                        break;
                    case DataType.String:
                        cell.DataType = new EnumValue<CellValues>(CellValues.String);
                        break;
                }
            }
        }

        /// <summary>
        /// GetWorkSheetPart by name
        /// </summary>
        /// <param name="workbookPart">
        /// Work book Part 
        /// </param>
        /// <param name="sheetName">
        /// sheet name
        /// </param>
        /// <returns>
        /// selected sheet
        /// </returns>
        public static WorksheetPart GetWorkSheetPart(WorkbookPart workbookPart, string sheetName)
        {
            Sheet sheet = null;
            if (!string.IsNullOrEmpty(sheetName))
                sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault(s => s.Name.Value.Equals(sheetName));
            else
                sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault();
            if (sheet != null)
            {
                return (WorksheetPart)workbookPart.GetPartById(sheet.Id);
            }

            return null;
        }

        public static MergeCells GetMergeCells(Worksheet worksheet)
        {
            MergeCells mergeCells;
            if (worksheet.Elements<MergeCells>().Any())
            {
                mergeCells = worksheet.Elements<MergeCells>().First();
            }
            else
            {
                mergeCells = new MergeCells();
                if (worksheet.Elements<CustomSheetView>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<CustomSheetView>().First());
                }
                else if (worksheet.Elements<DataConsolidate>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<DataConsolidate>().First());
                }
                else if (worksheet.Elements<SortState>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SortState>().First());
                }
                else if (worksheet.Elements<AutoFilter>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<AutoFilter>().First());
                }
                else if (worksheet.Elements<Scenarios>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<Scenarios>().First());
                }
                else if (worksheet.Elements<ProtectedRanges>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<ProtectedRanges>().First());
                }
                else if (worksheet.Elements<SheetProtection>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetProtection>().First());
                }
                else if (worksheet.Elements<SheetCalculationProperties>().Any())
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetCalculationProperties>().First());
                }
                else
                {
                    worksheet.InsertAfter(mergeCells, worksheet.Elements<SheetData>().First());
                }
            }

            return mergeCells;
        }

        /// <summary>
        /// The get cell.
        /// //Given a worksheet, a column name, and a row index, 
        /// //gets the cell at the specified column and 
        /// </summary>
        /// <param name="worksheet">
        /// The worksheet.
        /// </param>
        /// <param name="columnName">
        /// The column name.
        /// </param>
        /// <param name="rowIndex">
        /// The row index.
        /// </param>
        /// <returns>
        /// The <see cref="Cell"/>.
        /// </returns>
        public static Cell GetCell(Worksheet worksheet, int columnIndex, uint rowIndex)
        {
            Row row = GetRow(worksheet, rowIndex);
            if (row == null)
            {
                return null;
            }

            var columnName = GetColumnName(columnIndex);
            string cellReference = GetColumnName(columnIndex) + rowIndex;
            return row.Elements<Cell>().Where(c => string.Compare(c.CellReference.Value, cellReference, true) == 0).FirstOrDefault();
        }

        /// <summary>
        /// The get row.
        /// Given a worksheet and a row index, return the row.
        /// </summary>
        /// <param name="worksheet">
        /// The worksheet.
        /// </param>
        /// <param name="rowIndex">
        /// The row index.
        /// </param>
        /// <returns>
        /// The <see cref="Row"/>.
        /// </returns>
        private static Row GetRow(Worksheet worksheet, uint rowIndex)
        {
            return worksheet.GetFirstChild<SheetData>().
              Elements<Row>().Where(r => r.RowIndex == rowIndex).First();
        }

        /// <summary>
        /// The generate workbook styles part 2 content.
        /// </summary>
        /// <param name="workbookStylesPart1">
        /// The workbook styles part 1.
        /// </param>
        public static void GenerateWorkbookStylesPart2Content(WorkbookStylesPart workbookStylesPart1)
        {
            Stylesheet stylesheet1 = workbookStylesPart1.Stylesheet;
            CellFormats cellFormats1 = stylesheet1.CellFormats;

            // Default
            UInt32Value fontID = CreateFont(stylesheet1, "Arial", 9, false);
            CellFormat cellFormat4 = new CellFormat() { NumberFormatId = (UInt32Value)14U, FontId = (UInt32Value)fontID, FillId = (UInt32Value)0U, BorderId = (UInt32Value)0U, FormatId = (UInt32Value)0U, ApplyNumberFormat = true, ApplyAlignment = true };
            Alignment alignment1 = new Alignment() { WrapText = true };
            cellFormat4.Append(alignment1);
            cellFormats1.Append(cellFormat4);

            //// Bold

            _multilineStyleId = cellFormats1.Count;
            var j = cellFormats1.Count;

        }

        /// <summary>
        /// The create border.
        /// </summary>
        /// <param name="styleSheet">
        /// The style sheet.
        /// </param>
        /// <returns>
        /// The <see cref="UInt32Value"/>.
        /// </returns>
        private static UInt32Value CreateBorder(Stylesheet styleSheet)
        {
            Border border = new Border();
            border.LeftBorder = new LeftBorder() { Style = BorderStyleValues.Thin };
            border.RightBorder = new RightBorder() { Style = BorderStyleValues.Thin };
            border.TopBorder = new TopBorder() { Style = BorderStyleValues.Thin };
            border.BottomBorder = new BottomBorder() { Style = BorderStyleValues.Thin };
            styleSheet.Borders.Append(border);
            UInt32Value result = styleSheet.Borders.Count;
            return result;
        }

        /// <summary>
        /// The create font.
        /// </summary>
        /// <param name="styleSheet">
        /// The style sheet.
        /// </param>
        /// <param name="fontName">
        /// The font name.
        /// </param>
        /// <param name="fontSize">
        /// The font size.
        /// </param>
        /// <param name="isBold">
        /// The is bold.
        /// </param>
        /// <returns>
        /// The <see cref="UInt32Value"/>.
        /// </returns>
        private static UInt32Value CreateFont(Stylesheet styleSheet, string fontName, double? fontSize, bool isBold)
        {
            Font font = new Font();

            if (!string.IsNullOrEmpty(fontName))
            {
                FontName name = new FontName()
                {
                    Val = fontName
                };
                font.Append(name);
            }

            if (fontSize != null)
            {
                FontSize size = new FontSize()
                {
                    Val = fontSize.Value
                };
                font.Append(size);
            }

            if (isBold == true)
            {
                Bold bold = new Bold();
                font.Append(bold);
            }

            styleSheet.Fonts.Append(font);
            UInt32Value result = styleSheet.Fonts.Count;
            return result;
        }

        /// <summary>
        /// The create cell format.
        /// </summary>
        /// <param name="styleSheet">
        /// The style sheet.
        /// </param>
        /// <param name="fontIndex">
        /// The font index.
        /// </param>
        /// <param name="fillIndex">
        /// The fill index.
        /// </param>
        /// <param name="numberFormatId">
        /// The number format id.
        /// </param>
        /// <returns>
        /// The <see cref="UInt32Value"/>.
        /// </returns>
        public static UInt32Value CreateCellFormat(Stylesheet styleSheet, UInt32Value fontIndex, UInt32Value fillIndex, UInt32Value numberFormatId)
        {
            CellFormat cellFormat = new CellFormat();

            if (fontIndex != null)
                cellFormat.FontId = fontIndex;

            if (fillIndex != null)
                cellFormat.FillId = fillIndex;

            if (numberFormatId != null)
            {
                cellFormat.NumberFormatId = numberFormatId;
                cellFormat.ApplyNumberFormat = BooleanValue.FromBoolean(true);
            }

            cellFormat.BorderId = _borderID;
            styleSheet.CellFormats.Append(cellFormat);
            var alignment = new Alignment() { WrapText = true };
            cellFormat.Append(alignment);
            UInt32Value result = styleSheet.CellFormats.Count;
            return result;
        }

        /// <summary>
        /// get Column Name
        /// </summary>
        /// <param name="columnIndex">column Index</param>
        /// <returns>Get Column Name</returns>
        public static string GetColumnName(int columnIndex)
        {
            string columnName = String.Empty;

            while (columnIndex > 0)
            {
                int modifier = (columnIndex - 1) % 26;
                columnName = Convert.ToChar(65 + modifier) + columnName;
                columnIndex = (columnIndex - modifier) / 26;
            }

            return columnName;
        }

        /// <summary>
        /// The CloneCell
        /// </summary>
        /// <param name="row"></param>
        /// <param name="startColumnIndex"></param>
        /// <param name="endColumnIndex"></param>
        /// <param name="cellTemplate"></param>        
        /// <param name="value"></param>
        public static void CloneCell(Row row, int startColumnIndex, int endColumnIndex, Cell cellTemplate, string value)
        {
            for (int i = startColumnIndex; i <= endColumnIndex; i++)
            {
                Cell cell = cellTemplate.Clone() as Cell ?? new Cell();
                cell.CellReference = GetCellReference(i, (int)row.RowIndex.Value);
                cell.CellValue = new CellValue(value);
                cell.DataType = CellValues.String;
                row.AppendChild(cell);
            }
        }

        /// <summary>
        /// Move rows down to make blank row before insert data
        /// </summary>
        /// <param name="data">SheetData data</param>
        /// <param name="startIndex">start index</param>
        /// <param name="distance">distance from old index</param>
        public static void MoveRowDown(SheetData data, int startIndex, int distance)
        {
            if (distance > 0)
            {
                var rows = data.Descendants<Row>().Where(r => r.RowIndex >= startIndex);
                foreach (Row row in rows)
                {
                    uint newRowIndex = Convert.ToUInt32(row.RowIndex + distance);
                    foreach (Cell cell in row.Elements<Cell>())
                    {
                        string cellReference = cell.CellReference.Value;
                        cell.CellReference =
                            new StringValue(cellReference.Replace(row.RowIndex.Value.ToString(), newRowIndex.ToString()));
                    }

                    row.RowIndex = new UInt32Value(newRowIndex);
                }
            }
        }

        /// <summary>
        /// get Column Name
        /// </summary>
        /// <param name="columnIndex">column Index</param>
        /// <param name="rowIndex">Row index </param>
        /// <returns>Get Column Name</returns>
        public static StringValue GetCellReference(int columnIndex, int rowIndex)
        {
            string columnName = string.Empty;

            while (columnIndex > 0)
            {
                int modifier = (columnIndex - 1) % 26;
                columnName = Convert.ToChar(65 + modifier) + columnName;
                columnIndex = (columnIndex - modifier) / 26;
            }

            return new StringValue(columnName + rowIndex);
        }

        public static void CreateMergeCell(MergeCells mergeCells, string mergeCellReference)
        {
            MergeCell mrgCell = new MergeCell();
            mrgCell.Reference = new StringValue(mergeCellReference);
            mergeCells.AppendChild(mrgCell);
        }

        public static void InsertDataRow(SheetData sheetData, Row row, int rowIndex)
        {
            var existed = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex.Value == rowIndex);
            if (existed != null)
            {
                existed.Remove();
            }

            Row before = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == rowIndex - 1);
            sheetData.InsertAfter(row, before);
        }

        public static void InsertDataRow(SheetData sheetData, Row row, UInt32Value rowIndex)
        {
            var existed = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex.Value == rowIndex.Value);
            if (existed != null)
            {
                existed.Remove();
            }

            Row before = sheetData.Elements<Row>().FirstOrDefault(r => r.RowIndex == rowIndex - 1);
            sheetData.InsertAfter(row, before);
        }

        public static Row CloneDataRow(Row rowTempate, int rowIndex)
        {
            Row row = rowTempate.Clone() as Row;
            row.RowIndex = (uint)rowIndex;
            foreach (Cell cell in row.Elements<Cell>())
            {
                cell.CellReference = cell.CellReference.Value.Replace(rowTempate.RowIndex.Value.ToString(), rowIndex.ToString());
            }

            return row;
        }

        public static Row CloneDataRow(Row rowTempate, uint rowIndex)
        {
            Row row = rowTempate.Clone() as Row;
            row.RowIndex = rowIndex;
            foreach (Cell cell in row.Elements<Cell>())
            {
                cell.CellReference = cell.CellReference.Value.Replace(rowTempate.RowIndex.Value.ToString(), rowIndex.ToString());
            }

            return row;
        }

        public static CellValues GetDataTypeFromType(Type type)
        {
            switch (type.FullName)
            {
                case "System.String":
                    return CellValues.String;
                case "System.Int32":
                case "System.Double":
                case "System.DateTime":
                    return CellValues.Number;
            }

            return CellValues.String;
        }

        public static void SetDropDownListValidator(Worksheet worksheet, string cell, string[] arrValue, string errorMessage = null)
        {
            if (arrValue == null || arrValue.Length == 0) return;

            string formulaValue = "\"" + string.Join(",", arrValue) + "\"";
            var dataValidation = new DataValidation
            {
                Type = DataValidationValues.List,
                AllowBlank = false,
                SequenceOfReferences = new ListValue<StringValue> { InnerText = cell },
                Formula1 = new Formula1(formulaValue),
                ShowErrorMessage = true
            };
            if (!string.IsNullOrEmpty(errorMessage))
            {
                dataValidation.Error = errorMessage;
            }

            var dvs = worksheet.GetFirstChild<DataValidations>();
            if (dvs == null)
            {
                dvs = new DataValidations();
                dvs.Append(dataValidation);
                dvs.Count = 1;
                var pageMarginsEl = worksheet.Descendants<PageMargins>().FirstOrDefault();
                if (pageMarginsEl != null)
                {
                    pageMarginsEl.InsertBeforeSelf(dvs);
                }
            }
            else
            {
                dvs.Count = dvs.Count + 1;
                dvs.Append(dataValidation);
            }
        }

        public static void SetTextLengthValidator(Worksheet worksheet, string cell, int maxLength, string errorMessage = null)
        {
            var dataValidation = new DataValidation
            {
                Type = DataValidationValues.TextLength,
                AllowBlank = true,
                SequenceOfReferences = new ListValue<StringValue> { InnerText = cell },
                Formula1 = new Formula1(maxLength.ToString()),
                ShowErrorMessage = true,
                Operator = DataValidationOperatorValues.LessThanOrEqual,
            };
            if (!string.IsNullOrEmpty(errorMessage))
            {
                dataValidation.Error = errorMessage;
            }

            var dvs = worksheet.GetFirstChild<DataValidations>();
            if (dvs == null)
            {
                dvs = new DataValidations();
                dvs.Append(dataValidation);
                dvs.Count = 1;
                var pageMarginsEl = worksheet.Descendants<PageMargins>().FirstOrDefault();
                if (pageMarginsEl != null)
                {
                    pageMarginsEl.InsertBeforeSelf(dvs);
                }
            }
            else
            {
                dvs.Count = dvs.Count + 1;
                dvs.Append(dataValidation);
            }
        }

        public static void SetYesNoValidator(Worksheet worksheet, string cell)
        {
            var dataValidation = new DataValidation
            {
                Type = DataValidationValues.List,
                AllowBlank = false,
                SequenceOfReferences = new ListValue<StringValue> { InnerText = cell },
                Formula1 = new Formula1("\"Yes,No\""),
                ShowErrorMessage = true
            };

            var dvs = worksheet.GetFirstChild<DataValidations>();
            if (dvs == null)
            {
                dvs = new DataValidations();
                dvs.Append(dataValidation);
                dvs.Count = 1;
                var pageMarginsEl = worksheet.Descendants<PageMargins>().FirstOrDefault();
                if (pageMarginsEl != null)
                {
                    pageMarginsEl.InsertBeforeSelf(dvs);
                }
            }
            else
            {
                dvs.Count = dvs.Count + 1;
                dvs.Append(dataValidation);
            }
        }
        #endregion
        #endregion
    }
}