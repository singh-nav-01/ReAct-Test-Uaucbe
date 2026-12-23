using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.UAUC
{
    public class ExportReportToExcelHandler : BaseHandler, ICommandHandler<ExportReportingCommand, ExportUaucReportViewModel>
    {
        public ExportReportToExcelHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<ExportUaucReportViewModel> ExecuteAsync(ExportReportingCommand request)
        {
            //switch (request.ReportName)
            //{
            //    case 0:
            //        return await ExportReportByLocation(request);
            //    case 1:
            //        return null;
            //    case 2:
            //        return null;
            //    case 3:
            //        return null;
            //    default:
            //        return null;
            //}

            #region Create Excel File
            //var locationDictionary = await unitOfWork.MDLocationRepository.GetQuery()
            //                            .Where(x => request.LocationIds.Contains(x.Id))
            //                            .ToDictionaryAsync(location => location.Id, location => location.Name);

            var credentialSourceDictionary = await unitOfWork.CredentialSourceRepository.GetQuery()
                                    .ToDictionaryAsync(c => c.Id, c => c.DomainName);

            var locationName = request.LocationId == null ? string.Empty : unitOfWork.MDLocationRepository.GetQuery()
                                    .Where(x => x.Id == request.LocationId.FirstOrDefault())
                                    .Select(x => x.Name).FirstOrDefault();
            var creteriaSearchData = new
            {
                FromMonth = Enum.GetName(typeof(EnumCommon.EnumMonth), request.FromMonth),
                ToMonth = Enum.GetName(typeof(EnumCommon.EnumMonth), request.ToMonth),
                Year = request.InYear.ToString(),
                Reporter = request.Reporter,
                ObserverCategory = request.ObserverCategoryId != null ?
                                        (request.ObserverCategoryId.Value == Guid.Empty ?
                                        "Contractor" : credentialSourceDictionary[request.ObserverCategoryId.Value]) : string.Empty,
                Location = locationName,

                //Location = unitOfWork.MDLocationRepository.GetQuery()
                //.Where(x => x.Id == (request.SelectedLocationId == null ? Guid.Empty : request.SelectedLocationId))
                //                    .Select(x => x.Name).FirstOrDefault(),
            };


            var stream = new MemoryStream();
            var xlWorkbook = new XLWorkbook();
            var title = request.Title;
            xlWorkbook.Worksheets.Add(title);
            var workSheet = xlWorkbook.Worksheet(title);

            // search criteria value
            var searchCriteriaResult = new List<UaucSearchCriteriaViewModel>
            {
                new UaucSearchCriteriaViewModel { KeyItem = "From:", ValueItem = creteriaSearchData.FromMonth },
                new UaucSearchCriteriaViewModel { KeyItem = "To:", ValueItem = creteriaSearchData.ToMonth  },
                new UaucSearchCriteriaViewModel { KeyItem = "Year:", ValueItem = creteriaSearchData.Year },
                new UaucSearchCriteriaViewModel { KeyItem = "Reporter/Observer Name:", ValueItem = creteriaSearchData.Reporter },
                new UaucSearchCriteriaViewModel { KeyItem = "Observer Category:", ValueItem = creteriaSearchData.ObserverCategory },
                new UaucSearchCriteriaViewModel { KeyItem = "Location:", ValueItem = creteriaSearchData.Location },
            };

            // create data table for filter result
            DataTable resultTable = new DataTable();
            resultTable = CreateFilterResultDataTable(request);
            // create title row
            workSheet.FirstCell().SetValue(title);
            var titleRange = workSheet.Range("A1:H1");
            titleRange.Merge();
            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Font.FontSize = 30;

            // Insert cell value
            var lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
            var firstColumn = workSheet.FirstColumn().ColumnNumber();

            // Insert Criteria table
            workSheet.Cell(lastRowUsed, firstColumn).InsertData(searchCriteriaResult);
            var searchCriteriaRange = workSheet.Range("A2:A7");
            searchCriteriaRange.Style.Font.Bold = true;

            // If reporting by hazard lassification then create table for chart data
            if (request.ReportName == (int)Constant.TypeOfReporting.ReportingByHazardClassification)
            {
                var unSafeActData = request.HazardChartData.Where(x => x.Hazard.Equals(HazardClassification.UnsafeAct)).FirstOrDefault();
                var unSafeConditionData = request.HazardChartData.Where(x => x.Hazard.Equals(HazardClassification.UnsafeCondition)).FirstOrDefault();
                var safeActData = request.HazardChartData.Where(x => x.Hazard.Equals(HazardClassification.SafeAct)).FirstOrDefault();

                DataTable unSafeActTable = CreateTableForHazardClassificationChart(unSafeActData);
                DataTable unSafeConditionTable = CreateTableForHazardClassificationChart(unSafeConditionData);
                DataTable safeActTable = CreateTableForHazardClassificationChart(safeActData);


                //UnSafe Act Chart 
                lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                var unSafeActTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn);
                unSafeActTableTitle.SetValue("Unsafe Act Chart");
                unSafeActTableTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                unSafeActTableTitle.Style.Font.Bold = true;
                unSafeActTableTitle.Style.Font.FontSize = 14;
                unSafeActTableTitle.CellBelow().InsertTable(unSafeActTable);

                //UnSafe Condition Chart
                lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                var unSafeConditionTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn);
                unSafeConditionTableTitle.SetValue("Unsafe Condition Chart");
                unSafeConditionTableTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                unSafeConditionTableTitle.Style.Font.Bold = true;
                unSafeConditionTableTitle.Style.Font.FontSize = 14;
                unSafeConditionTableTitle.CellBelow().InsertTable(unSafeConditionTable);

                //Safe Act Chart
                lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                var safeActTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn);
                safeActTableTitle.SetValue("Safe Act Chart");
                safeActTableTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                safeActTableTitle.Style.Font.Bold = true;
                safeActTableTitle.Style.Font.FontSize = 14;
                safeActTableTitle.CellBelow().InsertTable(safeActTable);


                #region unused
                //DataTable unSafeActTable = CreateTableForHazardChart(unSafeActData);
                //DataTable unSafeConditionTable = CreateTableForHazardChart(unSafeConditionData);
                //DataTable safeActTable = CreateTableForHazardChart(safeActData);

                //lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                //var unSafeActTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn + 1);
                //unSafeActTableTitle.SetValue("UnSafe Act Chart");
                //var openStatus = workSheet.Cell(lastRowUsed + 3, firstColumn);
                //openStatus.SetValue("Open");
                //openStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //var closedStatus = workSheet.Cell(lastRowUsed + 4, firstColumn);
                //closedStatus.SetValue("Closed");
                //closedStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //openStatus.CellRight().CellAbove().InsertTable(unSafeActTable);

                //lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                //var unSafeConditionTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn + 1);
                //unSafeConditionTableTitle.SetValue("UnSafe Condition Chart");
                //openStatus = workSheet.Cell(lastRowUsed + 3, firstColumn);
                //openStatus.SetValue("Open");
                //openStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //closedStatus = workSheet.Cell(lastRowUsed + 4, firstColumn);
                //closedStatus.SetValue("Closed");
                //closedStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //openStatus.CellRight().CellAbove().InsertTable(unSafeConditionTable);

                //lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
                //var safeActTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn + 1);
                //safeActTableTitle.SetValue("Safe Act Chart");
                //openStatus = workSheet.Cell(lastRowUsed + 3, firstColumn);
                //openStatus.SetValue("Open");
                //openStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //closedStatus = workSheet.Cell(lastRowUsed + 4, firstColumn);
                //closedStatus.SetValue("Closed");
                //closedStatus.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                //openStatus.CellRight().CellAbove().InsertTable(safeActTable);
                #endregion
            }

            // Insert filter result table
            lastRowUsed = workSheet.LastRowUsed().RowBelow().RowNumber();
            var resultTableTitle = workSheet.Cell(lastRowUsed + 1, firstColumn);
            resultTableTitle.SetValue("Filter Data Result");
            resultTableTitle.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            resultTableTitle.Style.Font.Bold = true;
            resultTableTitle.Style.Font.FontSize = 14;
            lastRowUsed = workSheet.LastRowUsed().RowNumber();
            workSheet.Cell(lastRowUsed + 1, firstColumn).InsertTable(resultTable);
            var lastValueColumn = resultTable.Columns.Count;
            var rowValueCount = resultTable.Rows.Count;
            if (request.Title == "Report by Location")
            {
                for (int i = 1; i <= rowValueCount; i++)
                {
                    for (int j = lastValueColumn; j >= 2; j--)
                    {
                        var valueCell = workSheet.Cell(lastRowUsed + 1 + i, j).Value;
                        workSheet.Cell(lastRowUsed + 1 + i, j).Value = Convert.ToInt32(valueCell);
                    }
                }
            }

            if (request.Title == "Report by Observer Name")
            {
                for (int i = 1; i <= rowValueCount; i++)
                {
                    for (int j = lastValueColumn; j >= 4; j--)
                    {
                        var valueCell = workSheet.Cell(lastRowUsed + 1 + i, j).Value;
                        workSheet.Cell(lastRowUsed + 1 + i, j).Value = Convert.ToInt32(valueCell);
                    }
                }
            }


            workSheet.Columns().AdjustToContents();
            workSheet.FirstColumn().Width = 50;
            workSheet.FirstColumn().Style.Alignment.WrapText = true;
            xlWorkbook.SaveAs(stream);

            var fileName = "Reporting_by_Location";
            switch (request.ExportType)
            {
                case "Excel":
                    fileName = fileName + ".xlxs";
                    break;
                case "PDF":
                    fileName = fileName + ".pdf";
                    break;
            }
            var exportUAUCReportResult = new ExportUaucReportViewModel();
            exportUAUCReportResult.Content = stream.ToArray();
            exportUAUCReportResult.FileName = Path.GetFileName(fileName);
            #endregion

            return exportUAUCReportResult;
        }

        private DataTable CreateTableForHazardClassificationChart(ReportingByHazardChartViewModel hazardData)
        {
            DataTable dataTable = new DataTable();
            var listChecklist = hazardData.Labels;
            var openChecklist = hazardData.Items.Where(x => x.Name.Equals("Open")).Select(x => x.Data).FirstOrDefault();
            var closedChecklist = hazardData.Items.Where(x => x.Name.Equals("Closed")).Select(x => x.Data).FirstOrDefault();

            dataTable.Columns.Add("Check List");
            dataTable.Columns.Add("Open Status");
            dataTable.Columns.Add("Closed Status");

            for (int i = 0; i < listChecklist.Count(); i++)
            {
                dataTable.Rows.Add(listChecklist[i], openChecklist[i], closedChecklist[i]);
            }

            return dataTable;
        }

        private DataTable CreateTableForHazardChart(ReportingByHazardChartViewModel hazardData)
        {
            DataTable dataTable = new DataTable();

            // Set checklist name as column
            var listChecklist = hazardData.Labels;
            foreach (var checklist in listChecklist)
            {
                dataTable.Columns.Add(checklist);
            }

            // Set checklist status data as row
            var openChecklist = hazardData.Items.Where(x => x.Name.Equals("Open")).Select(x => x.Data).FirstOrDefault();

            DataRow openRow = dataTable.NewRow();
            for (int i = 0; i < openChecklist.Count(); i++)
            {
                openRow[dataTable.Columns[i]] = openChecklist[i];
            }
            dataTable.Rows.Add(openRow);

            var closedChecklist = hazardData.Items.Where(x => x.Name.Equals("Closed")).Select(x => x.Data).FirstOrDefault();
            DataRow closedRow = dataTable.NewRow();
            for (int i = 0; i < closedChecklist.Count(); i++)
            {
                closedRow[dataTable.Columns[i]] = closedChecklist[i];
            }
            dataTable.Rows.Add(closedRow);

            //dataTable.Rows.Add(openChecklist);
            //dataTable.Rows.Add(closedChecklist);

            return dataTable;
        }

        private DataTable CreateFilterResultDataTable(ExportReportingCommand request)
        {
            DataTable resultTable = new DataTable();
            switch (request.ReportName)
            {
                case 0:
                    {
                        resultTable.Columns.Add("Location");
                        resultTable.Columns.Add("Unsafe Act");
                        resultTable.Columns.Add("Unsafe Condition");
                        resultTable.Columns.Add("Safe Act");
                        resultTable.Columns.Add("Total");
                        resultTable.Columns.Add("Total Action Item");
                        foreach (var item in request.FilterLocationData)
                        {
                            resultTable.Rows.Add(item.LocationName, item.Ua, item.Uc, item.SafeAct, item.Total, item.TotalActionitem);
                        }
                        break;
                    }
                case 1:
                    {
                        resultTable.Columns.Add("Reporter/ Observer Name");
                        resultTable.Columns.Add("Observer Category");
                        resultTable.Columns.Add("Location");
                        resultTable.Columns.Add("Unsafe Act");
                        resultTable.Columns.Add("Unsafe Condition");
                        resultTable.Columns.Add("Safe Act");
                        resultTable.Columns.Add("Total");
                        foreach (var item in request.FilterObserverNameData)
                        {
                            resultTable.Rows.Add(item.Reporter, item.ObserverCategory, item.LocationName, item.Ua, item.Uc, item.SafeAct, item.Total);
                        }
                        break;
                    }
                case 2:
                    {
                        resultTable.Columns.Add("Observation");
                        resultTable.Columns.Add("Classification");
                        resultTable.Columns.Add("Reporter/ Observer Name");
                        resultTable.Columns.Add("Status");
                        resultTable.Columns.Add("Obervation Date");
                        resultTable.Columns.Add("Check List");
                        foreach (var item in request.FilterHazardData)
                        {
                            resultTable.Rows.Add(item.Observation, item.Classification, item.Reporter, item.Status, item.ObservationDate, item.ChecklistName);
                        }
                        break;
                    }
                case 3:
                    return resultTable;
            }
            return resultTable;
        }
    }
}
