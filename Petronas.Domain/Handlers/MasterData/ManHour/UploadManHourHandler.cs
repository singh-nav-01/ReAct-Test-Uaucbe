using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UploadManHourHandler : BaseHandler, ICommandHandler<UploadManHourCommand, UploadManHourViewModel>
    {
        public UploadManHourHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<UploadManHourViewModel> ExecuteAsync(UploadManHourCommand request)
        {
            if (request == null || request.FileBase64 == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Please choose file before Submit");

            var excelFileStream = new MemoryStream(request.FileBase64);

            UploadManHourViewModel result = null;
            using (var excelDoc = new XLWorkbook(excelFileStream))
            {
                var workSheet = excelDoc.Worksheet(1);
                var uploadSummaryInfor = new ManHourUploadSummaryInfor();
                ReadManHourInforFromExcel(workSheet, uploadSummaryInfor);
                if (uploadSummaryInfor.ManHourInforList.Any())
                {
                    var uploadSuccessRecord = ImportManHourIntoDatabase(uploadSummaryInfor);
                    if (uploadSuccessRecord)
                    {
                        unitOfWork.DataContext.Database.CommandTimeout = 360;
                        unitOfWork.DataContext.Database.ExecuteSqlCommandAsync($"EXEC [dbo].[SP_SYNC_DATA_MANHOURS]");
                    }
                }

                if (uploadSummaryInfor.ImportFailMessages.Any() || uploadSummaryInfor.ImportSuccessMessages.Any())
                    result = AddValidationToExcel(request, uploadSummaryInfor);
            }

            return result;
        }

        #region Private Methods

        /// <summary>
        /// Import data into DB
        /// </summary>
        private bool ImportManHourIntoDatabase(ManHourUploadSummaryInfor summaryInfor)
        {
            var result = false;
            var ctx = unitOfWork.DataContext;
            using (var scope = ctx.Database.BeginTransaction())
            {
                const string lockQuery = @"SELECT TOP 0 Id FROM [dbo].[UAUCManhour] WITH (TABLOCKX, HOLDLOCK)";
                unitOfWork.DataContext.Database.ExecuteSqlCommand(lockQuery);

                foreach (var manHourItem in summaryInfor.ManHourInforList)
                {
                    var manHourEntity = new UAUCManhour
                    {
                        Id = Guid.NewGuid(),
                        ReportNo = manHourItem.ReportNo,
                        OpuId = manHourItem.OpuId,
                        BuId = manHourItem.BuId,
                        Month = manHourItem.Month,
                        Year = manHourItem.Year,
                        Status = manHourItem.Status,
                        Kpi = manHourItem.Kpi,
                        KpiValue = manHourItem.KpiValue,
                        MARSUpdatedAt = manHourItem.MARSUpdatedAt,

                        InsertedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };

                    unitOfWork.UAUCManhourRepository.AddOrUpdate(x => new { x.ReportNo, x.OpuId, x.BuId, x.Month, x.Year, x.Status, x.Kpi }, manHourEntity);
                    try
                    {
                        int numberRecordSaved = unitOfWork.SaveChanges();
                        if (!result)
                            result = numberRecordSaved > 0;

                        AddMessage(summaryInfor.ImportSuccessMessages, manHourItem.RowIndex, "Import successfully");
                    }
                    catch (Exception ex)
                    {
                        AddMessage(summaryInfor.ImportFailMessages, manHourItem.RowIndex, $"Insert into database fail: {ex.Message}");
                    }
                }

                scope.Commit();
            }

            return result;
        }

        /// <summary>
        /// Read Man Hour information from upload file
        /// </summary>
        private void ReadManHourInforFromExcel(IXLWorksheet worksheet, ManHourUploadSummaryInfor uploadSummaryInfor)
        {
            // GET all MDEnterprise
            var enterpriseList = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToList();

            var lastRowUsed = worksheet.LastRowUsed().RowNumber();
            for (int rowIndex = 2; rowIndex <= lastRowUsed; rowIndex++)
            {
                if (worksheet.Row(rowIndex).IsEmpty())
                    break;

                var manHourInfor = new ManHourInfor
                {
                    RowIndex = rowIndex,
                    ReportNo = worksheet.Cell(rowIndex, ManHourColumn.ReportNo).Value.ToString(),
                    OpuName = worksheet.Cell(rowIndex, ManHourColumn.Opu).Value.ToString(),
                    BuName = worksheet.Cell(rowIndex, ManHourColumn.Bu).Value.ToString(),
                    Month = Convert.ToByte(worksheet.Cell(rowIndex, ManHourColumn.Month).Value.ToString()),
                    Year = Convert.ToInt32(worksheet.Cell(rowIndex, ManHourColumn.Year).Value.ToString()),
                    Status = worksheet.Cell(rowIndex, ManHourColumn.Status).Value.ToString(),
                    Kpi = worksheet.Cell(rowIndex, ManHourColumn.Kpi).Value.ToString(),
                    KpiValue = ValidateDecimal(worksheet.Cell(rowIndex, ManHourColumn.KpiValue).Value.ToString(), uploadSummaryInfor, rowIndex, worksheet.Cell(1, ManHourColumn.KpiValue).Value.ToString()),
                    MARSUpdatedAt = ValidateDateTime(worksheet.Cell(rowIndex, ManHourColumn.UpdateAt).RichText.ToString(), uploadSummaryInfor, rowIndex, worksheet.Cell(1, ManHourColumn.UpdateAt).Value.ToString()),
                };

                // Validate OPU
                var opu = enterpriseList.FirstOrDefault(x => x.Name == manHourInfor.OpuName);
                if (opu == null)
                    AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, "OPU not exist");
                else
                    manHourInfor.OpuId = opu.Id;

                // Validate BU
                var bu = enterpriseList.FirstOrDefault(x => x.Name == manHourInfor.BuName);
                if (bu == null)
                    AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, "BU not exist");
                else
                    manHourInfor.BuId = bu.Id;

                // If pass all valid, then add
                if (!uploadSummaryInfor.ImportFailMessages.ContainsKey(rowIndex))
                    uploadSummaryInfor.ManHourInforList.Add(manHourInfor);
            }
        }

        private decimal? ValidateDecimal(string number, ManHourUploadSummaryInfor uploadSummaryInfor, int rowIndex, string colName)
        {
            try
            {
                if (number.Equals("null", StringComparison.InvariantCultureIgnoreCase))
                    return null;

                Decimal.TryParse(number, out decimal result);
                return result;
            }
            catch (Exception)
            {
                AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, $"{colName} should be decimal");
                return null;
            }
        }

        /// <summary>
        /// Validate Datetime
        /// </summary>
        private DateTime ValidateDateTime(string d, ManHourUploadSummaryInfor uploadSummaryInfor, int rowIndex, string colName)
        {
            try
            {
                // TODO: Mars Team should change format of "UpdatedAt" column, then uncomment this code
                //var date = DateTime.ParseExact(d, new string[] {
                //    "MM/d/yyyy",
                //    "MM/dd/yyyy",
                //    "M/d/yyyy",
                //    "M/dd/yyyy",
                //    "MM/d/yyyy hh:mm:ss tt",
                //    "M/d/yyyy hh:mm:ss tt",
                //    "M/dd/yyyy hh:mm:ss tt",
                //    "MM/dd/yyyy hh:mm:ss tt"
                //}, CultureInfo.InvariantCulture, DateTimeStyles.None);
                var date = DateTime.FromOADate(Convert.ToDouble(d));
                return date;
            }
            catch (Exception)
            {
                AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, $"{colName}'s format should be MM/DD/YYYY (Ex: 12/30/2021)");
                return new DateTime();
            }
        }

        private void AddMessage(Dictionary<int, string> messageDictionary, int rowNumber, string errorMessage)
        {
            var rowIndex = messageDictionary.FirstOrDefault(m => m.Key == rowNumber);
            if (rowIndex.Key == 0)
                messageDictionary.Add(rowNumber, errorMessage);
            else
                messageDictionary[rowIndex.Key] += "; " + errorMessage;
        }

        /// <summary>
        /// Add Validation for uploaded Excel
        /// </summary>
        private UploadManHourViewModel AddValidationToExcel(UploadManHourCommand request, ManHourUploadSummaryInfor summaryInfor)
        {
            var excelFileStream = new MemoryStream(request.FileBase64);
            using (var document = new XLWorkbook(excelFileStream))
            {
                AddMessageToExcel(document, summaryInfor.ImportFailMessages, summaryInfor.ImportSuccessMessages);

                var stream = new MemoryStream();
                document.SaveAs(stream);
                stream.Position = 0;
                var newFileName = Path.GetFileNameWithoutExtension(request.FileName) + "_Result" + Path.GetExtension(request.FileName);
                var resultFile = new UploadManHourViewModel()
                {
                    SuccessRecords = summaryInfor.ImportSuccessMessages.Count(),
                    FailedRecords = summaryInfor.ImportFailMessages.Count(),
                    FileName = newFileName,
                    FileStream = stream,
                };

                return resultFile;
            }
        }

        private void AddMessageToExcel(XLWorkbook document, Dictionary<int, string> failMessage, Dictionary<int, string> successMessages)
        {
            var ws = document.Worksheet(1);
            var column = "J";

            if (failMessage != null && failMessage.Any())
            {
                var keys = failMessage.Keys;
                foreach (var key in keys)
                {
                    ws.Cell(key, column).Value = failMessage[key];
                    ws.Cell(key, column).RichText.SetFontColor(XLColor.Red);
                    ws.Cell(key, column).WorksheetColumn().AdjustToContents();
                }
            }

            if (successMessages != null && successMessages.Any())
            {
                var keys = successMessages.Keys;
                foreach (var key in keys)
                {
                    ws.Cell(key, column).Value = successMessages[key];
                    ws.Cell(key, column).RichText.SetFontColor(XLColor.Green);
                    ws.Cell(key, column).WorksheetColumn().AdjustToContents();
                }
            }
        }
        #endregion

        #region Private class
        private class ManHourUploadSummaryInfor
        {
            public ManHourUploadSummaryInfor()
            {
                ImportSuccessMessages = new Dictionary<int, string>();
                ImportFailMessages = new Dictionary<int, string>();
                ManHourInforList = new List<ManHourInfor>();
            }

            public Dictionary<int, string> ImportSuccessMessages { get; set; }
            public Dictionary<int, string> ImportFailMessages { get; set; }
            public List<ManHourInfor> ManHourInforList { get; set; }
        }

        private class ManHourInfor
        {
            public int RowIndex { get; set; }

            public string ReportNo { get; set; }
            public int Year { get; set; }
            public byte Month { get; set; }
            public string Status { get; set; }
            public string Kpi { get; set; }
            public decimal? KpiValue { get; set; }
            public Guid? OpuId { get; set; }
            public string OpuName { get; set; }
            public Guid? BuId { get; set; }
            public string BuName { get; set; }
            public DateTime MARSUpdatedAt { get; set; }
        }

        private struct ManHourColumn
        {
            public const string ReportNo = "A";
            public const string Opu = "B";
            public const string Bu = "C";
            public const string Month = "D";
            public const string Year = "E";
            public const string Status = "F";
            public const string Kpi = "G";
            public const string KpiValue = "H";
            public const string UpdateAt = "I";
        }
        #endregion
    }
}
