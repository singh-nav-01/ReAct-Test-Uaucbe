using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UploadIncidentHandler : BaseHandler, ICommandHandler<UploadIncidentCommand, UploadIncidentViewModel>
    {
        public UploadIncidentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<UploadIncidentViewModel> ExecuteAsync(UploadIncidentCommand request)
        {
            if (request == null || request.FileBase64 == null)
                throw new ArgumentException(Constant.ErrorFromServer + "Please choose file before Submit");

            var excelFileStream = new MemoryStream(request.FileBase64);

            UploadIncidentViewModel result = null;
            using (var excelDoc = new XLWorkbook(excelFileStream))
            {
                var workSheet = excelDoc.Worksheet(1);
                var uploadSummaryInfor = new IncidentUploadSummaryInfor();
                ReadIncidentInforFromExcel(workSheet, uploadSummaryInfor);
                if (uploadSummaryInfor.IncidentInforList.Any())
                    ImportIncidentIntoDatabase(uploadSummaryInfor);

                if (uploadSummaryInfor.ImportFailMessages.Any() || uploadSummaryInfor.ImportSuccessMessages.Any())
                    result = AddValidationToExcel(request, uploadSummaryInfor);
            }

            return result;
        }

        #region Private Methods

        /// <summary>
        /// Import data into DB
        /// </summary>
        private void ImportIncidentIntoDatabase(IncidentUploadSummaryInfor summaryInfor)
        {
            var ctx = unitOfWork.DataContext;
            using (var scope = ctx.Database.BeginTransaction())
            {
                const string lockQuery = @"SELECT TOP 0 Id FROM [dbo].[UAUCIncident] WITH (TABLOCKX, HOLDLOCK)";
                unitOfWork.DataContext.Database.ExecuteSqlCommand(lockQuery);

                var incidentList = unitOfWork.UAUCIncidentRepository.GetQuery()
                        .Select(x => new
                        {
                            x.Id,
                            x.IncidentNo
                        });

                foreach (var IncidentItem in summaryInfor.IncidentInforList)
                {
                    var incidentEntity = new UAUCIncident
                    {
                        Id = Guid.NewGuid(),
                        IncidentNo = IncidentItem.IncidentNo,
                        IncidentTitle = IncidentItem.IncidentTitle,
                        IncidentDescription = IncidentItem.IncidentDescription,
                        IncidentType = IncidentItem.IncidentType,
                        IncidentDateTime = IncidentItem.IncidentDateTime,
                        LocationName = IncidentItem.LocationName,
                        OpuName = IncidentItem.OpuName,
                        OpuId = IncidentItem.OpuId,
                        Status = IncidentItem.Status,
                        IsDeleted = IncidentItem.IsDeleted,
                        //InsertedBy = IncidentItem.InsertedBy,
                        InsertedAt = IncidentItem.InsertedDateTime,
                        //InsertedBy = IncidentItem.UpdatedBy,
                        UpdatedAt = IncidentItem.UpdatedDateTime,
                        Source = DalConstant.UAUCInsightSource.EXCEL
                    };

                    var incident = incidentList.FirstOrDefault(x => x.IncidentNo == IncidentItem.IncidentNo);
                    if (incident != null)
                    {
                        incidentEntity.Id = incident.Id;
                    }

                    unitOfWork.UAUCIncidentRepository.AddOrUpdate(x => new
                    {
                        x.IncidentNo,
                    }, incidentEntity);
                    try
                    {
                        unitOfWork.SaveChanges();
                        AddMessage(summaryInfor.ImportSuccessMessages, IncidentItem.RowIndex, "Import successfully");
                    }
                    catch (Exception ex)
                    {
                        AddMessage(summaryInfor.ImportFailMessages, IncidentItem.RowIndex, $"Insert into database fail: {ex.Message}");
                    }
                }

                scope.Commit();
            }
        }

        /// <summary>
        /// Read Incident information from upload file
        /// </summary>
        private void ReadIncidentInforFromExcel(IXLWorksheet worksheet, IncidentUploadSummaryInfor uploadSummaryInfor)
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

                var IncidentInfor = new IncidentInfor
                {
                    RowIndex = rowIndex,
                    IncidentNo = worksheet.Cell(rowIndex, IncidentColumn.IncidentNo).Value.ToString(),
                    IncidentTitle = worksheet.Cell(rowIndex, IncidentColumn.IncidentTitle).Value.ToString(),
                    IncidentDescription = worksheet.Cell(rowIndex, IncidentColumn.IncidentDescription).Value.ToString(),
                    IncidentType = worksheet.Cell(rowIndex, IncidentColumn.IncidentType).Value.ToString(),
                    IncidentDateTime = ValidateDateTime(worksheet.Cell(rowIndex, IncidentColumn.IncidentDateTime).RichText.ToString(), uploadSummaryInfor, rowIndex, worksheet.Cell(1, IncidentColumn.IncidentDateTime).Value.ToString()),
                    LocationName = worksheet.Cell(rowIndex, IncidentColumn.LocationName).Value.ToString(),
                    OpuName = worksheet.Cell(rowIndex, IncidentColumn.OpuName).Value.ToString(),
                    Status = worksheet.Cell(rowIndex, IncidentColumn.Status).Value.ToString(),
                    IsDeleted = worksheet.Cell(rowIndex, IncidentColumn.IsDeleted).Value.ToString().Equals("0") ? false : true,
                    InsertedBy = Guid.Parse(worksheet.Cell(rowIndex, IncidentColumn.InsertedBy).Value.ToString()),
                    InsertedDateTime = ValidateDateTime(worksheet.Cell(rowIndex, IncidentColumn.InsertedDateTime).RichText.ToString(), uploadSummaryInfor, rowIndex, worksheet.Cell(1, IncidentColumn.InsertedDateTime).Value.ToString()),
                    UpdatedBy = Guid.Parse(worksheet.Cell(rowIndex, IncidentColumn.InsertedBy).Value.ToString()),
                    UpdatedDateTime = ValidateDateTime(worksheet.Cell(rowIndex, IncidentColumn.UpdatedDateTime).RichText.ToString(), uploadSummaryInfor, rowIndex, worksheet.Cell(1, IncidentColumn.UpdatedDateTime).Value.ToString()),
                };

                // Validate OPU
                var opu = enterpriseList.FirstOrDefault(x => x.Name == IncidentInfor.OpuName);
                if (opu == null)
                    AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, "OPU not exist");
                else
                    IncidentInfor.OpuId = opu.Id;

                // If pass all valid, then add
                if (!uploadSummaryInfor.ImportFailMessages.ContainsKey(rowIndex))
                    uploadSummaryInfor.IncidentInforList.Add(IncidentInfor);
            }
        }

        /// <summary>
        /// Validate Datetime
        /// </summary>
        private DateTime ValidateDateTime(string d, IncidentUploadSummaryInfor uploadSummaryInfor, int rowIndex, string colName)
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
                var date = DateTime.ParseExact(d, "yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
                return date;
            }
            catch (Exception)
            {
                AddMessage(uploadSummaryInfor.ImportFailMessages, rowIndex, $"{colName}'s format should be YYYY-MM-DD hh:mm:ss.sss (Ex: 2019-11-15 01:00:49.643)");
                return new DateTime();
            }
        }

        private void AddMessage(Dictionary<int, string> messageDictionary, int rowNumber, string errorMessage)
        {
            var rowIndex = messageDictionary.FirstOrDefault(m => m.Key == rowNumber);
            if (rowIndex.Key == 0)
                messageDictionary.Add(rowNumber, errorMessage);
            else
                messageDictionary[rowIndex.Key] += Environment.NewLine + errorMessage;
        }

        /// <summary>
        /// Add Validation for uploaded Excel
        /// </summary>
        private UploadIncidentViewModel AddValidationToExcel(UploadIncidentCommand request, IncidentUploadSummaryInfor summaryInfor)
        {
            var excelFileStream = new MemoryStream(request.FileBase64);
            using (var document = new XLWorkbook(excelFileStream))
            {
                AddMessageToExcel(document, summaryInfor.ImportFailMessages, summaryInfor.ImportSuccessMessages);

                var stream = new MemoryStream();
                document.SaveAs(stream);
                stream.Position = 0;
                var newFileName = Path.GetFileNameWithoutExtension(request.FileName) + "_Result" + Path.GetExtension(request.FileName);
                var resultFile = new UploadIncidentViewModel()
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
            var column = "O";

            if (failMessage != null && failMessage.Any())
            {
                var keys = failMessage.Keys;
                foreach (var key in keys)
                {
                    ws.Cell(key, column).Value = failMessage[key];
                    ws.Cell(key, column).RichText.SetFontColor(XLColor.Red);
                    ws.Cell(key, column).Style.Alignment.WrapText = true;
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
        private class IncidentUploadSummaryInfor
        {
            public IncidentUploadSummaryInfor()
            {
                ImportSuccessMessages = new Dictionary<int, string>();
                ImportFailMessages = new Dictionary<int, string>();
                IncidentInforList = new List<IncidentInfor>();
            }

            public Dictionary<int, string> ImportSuccessMessages { get; set; }
            public Dictionary<int, string> ImportFailMessages { get; set; }
            public List<IncidentInfor> IncidentInforList { get; set; }
        }

        private class IncidentInfor
        {
            public int RowIndex { get; set; }

            public string IncidentNo { get; set; }
            public string IncidentTitle { get; set; }
            public string IncidentDescription { get; set; }
            public string IncidentType { get; set; }
            public DateTime IncidentDateTime { get; set; }
            public string LocationName { get; set; }
            public Guid? LocationId { get; set; }
            public string Status { get; set; }
            public string OpuName { get; set; }
            public Guid? OpuId { get; set; }
            public bool IsDeleted { get; set; }
            public Guid? InsertedBy { get; set; }
            public DateTime InsertedDateTime { get; set; }
            public Guid? UpdatedBy { get; set; }
            public DateTime UpdatedDateTime { get; set; }
        }

        private struct IncidentColumn
        {
            public const string IncidentNo = "B";
            public const string IncidentTitle = "C";
            public const string IncidentDescription = "D";
            public const string IncidentType = "E";
            public const string IncidentDateTime = "F";
            public const string LocationName = "G";
            public const string OpuName = "H";
            public const string Status = "I";
            public const string IsDeleted = "J";
            public const string InsertedBy = "K";
            public const string InsertedDateTime = "L";
            public const string UpdatedBy = "M";
            public const string UpdatedDateTime = "N";
        }
        #endregion
    }
}
