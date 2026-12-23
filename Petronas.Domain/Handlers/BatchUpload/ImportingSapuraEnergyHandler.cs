using Autofac;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Models;
using Petronas.Domain.Models.BatchUpload;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ImportingSapuraEnergyHandler : BaseHandler, ICommandHandler<ImportSapuraEnergyCommand, ImportItemSapuraEnergy>
    {
        #region Declarations

        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        private bool _isErrorSheetName;
        private bool _isErrorColumn;
        private bool _isValidUAUCImport;
        private bool _isErrorFormat;
        private bool _isBlankData;
        private int _totalRecords;

        #endregion

        #region Construction

        public ImportingSapuraEnergyHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        #endregion

        private List<string> lstCompanyEmployee = new List<string>
        {
            "PETRONAS",
            "SEARAH",
            "PCSB",
            "PETRONAS Carigali Sdn Bhd",
            "PETRONAS Carigali Sdn. Bhd.",
            "PETRONAS Carigali",
        };

        public async Task<ImportItemSapuraEnergy> ExecuteAsync(ImportSapuraEnergyCommand request)
        {
            var lstBatchLoad = ReadDataTemplate(request);

            var result = new ImportItemSapuraEnergy()
            {
                TemplateBatchImport = lstBatchLoad,
                IsErrorColumn = _isErrorColumn,
                IsErrorSheetName = _isErrorSheetName,
                IsValidUAUC = _isValidUAUCImport,
                IsErrorFormat = _isErrorFormat,
                IsBlankData = _isBlankData,
                TotalRecord = _totalRecords
            };

            return result;

        }

        private List<ImportItemSapuraEnergyData> ReadDataTemplate(ImportSapuraEnergyCommand request)
        {
            var lstBatchLoad = new List<ImportItemSapuraEnergyData>();

            try
            {
                var document = request.fileImport;

                var currentUser = unitOfWork.UserRepository.GetQuery(x => x.Id == _signInManager.CurrentUserId).FirstOrDefault();

                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

                var workbookPart = document.WorkbookPart;
                var sheets = workbookPart.Workbook.Descendants<Sheet>().ToList();

                var reportSheet = sheets.FirstOrDefault(s => s.Name == "SapuraEnergy");
                if (reportSheet == null)
                {
                    _isErrorSheetName = true;
                    return lstBatchLoad;
                }

                WorksheetPart wsPart = (WorksheetPart)workbookPart.GetPartById(reportSheet.Id);
                //get first row
                var row = wsPart.Worksheet.GetFirstChild<SheetData>().Elements<Row>().FirstOrDefault();
                var numberOfColumn = 0;
                if (row != null)
                {
                    var spans = row.Spans != null ? row.Spans.InnerText : "";
                    if (spans != String.Empty)
                    {
                        var delimiter = new char[1];
                        delimiter[0] = ':';
                        string[] columns = spans.Split(delimiter);
                        numberOfColumn = int.Parse(columns[1]);
                    }
                }

                int column = numberOfColumn;
                if (column != 20)
                {
                    _isErrorColumn = true;
                    return lstBatchLoad;
                }
                var startRow = 5;

                var checkValidTemplate = new List<string>()
                {
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.A + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.B + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.C + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.D + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.E + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.F + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.G + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.H + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.I + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.J + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.K + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.L + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.M + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.N + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.O + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.P + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.Q + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.R + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.S + startRow),
                    IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnName.T + startRow),
                };

                if (checkValidTemplate.Count > 0)
                {
                    var validateHeader = ValidateHeaderColumn(checkValidTemplate);

                    if (validateHeader)
                        return lstBatchLoad;

                    var endRow = GetTotalRow(workbookPart, reportSheet.Id) + 1;

                    _totalRecords = endRow - startRow;

                    // var reportSheetRows = RemoveRowNull(workbookPart, reportSheet.Id);

                    // var rowCount = reportSheetRows.Count();
                    if (endRow <= startRow)
                    {
                        _isBlankData = true;
                        return lstBatchLoad;
                    }

                    // var endorserEmail = ValidateEndorse(request.EndorserEmail, request.LocationId, opuId);
                    var activityName = ValidateActivity(request.ActivityName, opuId);
                    ValidateLocation(request.LocationName, opuId);
                    ValidateExtractLocation(request.ExactLocation);

                    var index = 1;
                    for (int i = startRow + 1; i <= endRow; i++)
                    {
                        var report = new ImportItemSapuraEnergyData()
                        {
                            UAUCId = Guid.NewGuid(),
                            No = index,
                            Status = IOReader.GetCellValue(document, reportSheet, "A" + i),
                            Rig = IOReader.GetCellValue(document, reportSheet, "B" + i),
                            RecordNo = IOReader.GetCellValue(document, reportSheet, "C" + i),
                            WeekNo = IOReader.GetCellValue(document, reportSheet, "D" + i),
                            ObservationDate = IOReader.GetCellValue(document, reportSheet, "E" + i),
                            Age = IOReader.GetCellValue(document, reportSheet, "F" + i),
                            PositiveorHazard = IOReader.GetCellValue(document, reportSheet, "G" + i),
                            HazardType = IOReader.GetCellValue(document, reportSheet, "H" + i),
                            HazardClass = IOReader.GetCellValue(document, reportSheet, "I" + i),
                            Observer = IOReader.GetCellValue(document, reportSheet, "J" + i),
                            Company = IOReader.GetCellValue(document, reportSheet, "K" + i),
                            Department = IOReader.GetCellValue(document, reportSheet, "L" + i),
                            GoodSpot = IOReader.GetCellValue(document, reportSheet, "M" + i),
                            StopWorkAuthorityUsed = IOReader.GetCellValue(document, reportSheet, "N" + i),
                            DescriptionofPositiveorHazardObservations = IOReader.GetCellValue(document, reportSheet, "O" + i),
                            DescriptionofActionsTaken = IOReader.GetCellValue(document, reportSheet, "P" + i),
                            HazardCategories = IOReader.GetCellValue(document, reportSheet, "Q" + i),
                            ActionParty = IOReader.GetCellValue(document, reportSheet, "R" + i),
                            CompletionDate = IOReader.GetCellValue(document, reportSheet, "S" + i),
                            CommentsFeedback = IOReader.GetCellValue(document, reportSheet, "T" + i),
                        };

                        if (report != null)
                        {

                            if (string.IsNullOrEmpty(report.Status) &&
                                string.IsNullOrEmpty(report.Rig) &&
                                string.IsNullOrEmpty(report.RecordNo) &&
                                string.IsNullOrEmpty(report.WeekNo) &&
                                string.IsNullOrEmpty(report.ObservationDate) &&
                                string.IsNullOrEmpty(report.Age) &&
                                string.IsNullOrEmpty(report.PositiveorHazard) &&
                                string.IsNullOrEmpty(report.HazardType) &&
                                string.IsNullOrEmpty(report.HazardClass) &&
                                string.IsNullOrEmpty(report.Observer) &&
                                string.IsNullOrEmpty(report.Company) &&
                                string.IsNullOrEmpty(report.Department) &&
                                string.IsNullOrEmpty(report.GoodSpot) &&
                                string.IsNullOrEmpty(report.StopWorkAuthorityUsed) &&
                                string.IsNullOrEmpty(report.DescriptionofPositiveorHazardObservations) &&
                                string.IsNullOrEmpty(report.DescriptionofActionsTaken) &&
                                string.IsNullOrEmpty(report.HazardCategories) &&
                                string.IsNullOrEmpty(report.ActionParty) &&
                                string.IsNullOrEmpty(report.CompletionDate) &&
                                string.IsNullOrEmpty(report.CommentsFeedback)
                                )
                            {
                                continue;
                            }

                            if (index > 200)
                            {
                                throw new ArgumentException(Constant.ErrorFromServer + "System only allows maximum 200 records to be uploaded in a single file.");
                            }

                            var validateData = ValidateUaucReport(report);

                            if (!string.IsNullOrEmpty(validateData.ErrorMessage))
                            {
                                _isValidUAUCImport = true;
                            }

                            lstBatchLoad.Add(validateData);
                        }

                        index++;
                    }

                    ValidateChecklist(lstBatchLoad, opuId);

                    var isError = lstBatchLoad.Where(x => !string.IsNullOrEmpty(x.ErrorMessage)).ToList();
                    if (!isError.Any())
                    {
                        lstBatchLoad = lstBatchLoad.Select(x =>
                        {
                            var model = new ImportItemSapuraEnergyData()
                            {
                                UAUCId = x.UAUCId,
                                No = x.No,
                                RegisteredUser = "Yes",
                                Reporter = currentUser.Email,
                                ActivityPerformedBy = !string.IsNullOrEmpty(x.Company) ? (lstCompanyEmployee.Any(c => c.ToLower() == x.Company.ToLower())
                                                            ? EnumerationItemName.ObserverCategory.Employee
                                                            : EnumerationItemName.ObserverCategory.Contractor) : EnumerationItemName.ObserverCategory.Contractor,
                                Company = x.Company,
                                ObservationDateTime = GetDatetime(x.ObservationDate),
                                Observation = x.DescriptionofPositiveorHazardObservations,
                                CorrectionImmediateAction = x.DescriptionofActionsTaken,
                                StopWork = x.StopWorkAuthorityUsed,
                                IsUnsafeAct = x.IsUnsafeAct,
                                IsUnsafeCondition = x.IsUnsafeCondition,
                                SafeAct = x.SafeAct,
                                Status = x.Status,
                                Level = x.StopWorkAuthorityUsed == "Yes" ? Constant.Level.LevelOne : "N/A",
                                OracleCompany = "Wells",
                                Remark = "N/A",
                                ObservationTypeItem = x.ObservationTypeItem,
                                Remarks = "Not Applicable",
                                Location = request.LocationName,
                                LocationId = request.LocationId,
                                Activity = activityName,
                                ActivityId = request.ActivityId,
                                ExactLocation = request.ExactLocation,
                                UaucReportOtherObserverItem = new UAUCReportOtherObserverItem
                                {
                                    IsRegisterUser = false,
                                    UserName = x.Observer
                                },
                                SWACategory = "No",
                                PTWNumber = "N/A",
                                PTWRelated = "No",
                                ListChecklistId = x.ListChecklistId,
                            };

                            model.ClosureRemark = GetClosureRemark(model);

                            EndorserAndResumption(model, request);

                            return model;

                        }).ToList();
                    }
                }
                return lstBatchLoad;
            }
            catch (Exception e)
            {
                throw;
            }
        }

        private void EndorserAndResumption(ImportItemSapuraEnergyData uaucReport, ImportSapuraEnergyCommand request)
        {
            var enableSwaCategory = ConfigurationManager.AppSettings["EnableSwaCategory"];
            if (uaucReport.StopWork == "Yes")
            {
                if (!string.IsNullOrEmpty(enableSwaCategory) && enableSwaCategory == "True")
                {
                    if (uaucReport.Level.Contains("Level 2 - Suspension of Work unit") || uaucReport.Level.Contains("Level 3 - Stop of the operation"))
                    {
                        uaucReport.ResumptionAuthority = request.EndorserAndResumptionEmail;
                    }
                    else if (uaucReport.ObservationTypeItem.IsUnsafeCondition)
                    {
                        if (uaucReport.Level.Contains(Constant.Level.LevelOne))
                        {
                            uaucReport.Endorser = request.EndorserAndResumptionEmail;
                        }
                    }
                }
                else
                {
                    if (uaucReport.ObservationTypeItem.IsUnsafeCondition)
                    {
                        if (uaucReport.Level.Contains(Constant.Level.LevelOne))
                        {
                            uaucReport.Endorser = request.EndorserAndResumptionEmail;
                        }
                    }
                }

            }
            else
            {
                if (uaucReport.ObservationTypeItem.IsUnsafeCondition)
                {
                    uaucReport.Endorser = request.EndorserAndResumptionEmail;
                }
            }
        }

        private ImportItemSapuraEnergyData ValidateUaucReport(ImportItemSapuraEnergyData uaucReport)
        {
            try
            {
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

                if (uaucReport.PositiveorHazard.ToLower() == "Positive".ToLower())
                {
                    uaucReport.ObservationTypeItem.IsSafeAct = true;
                    uaucReport.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.SafeAct;
                }
                else
                {
                    if (string.IsNullOrEmpty(uaucReport.PositiveorHazard))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                   string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                                   , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.PositiveorHazard) + Environment.NewLine;
                    }

                    if (string.IsNullOrEmpty(uaucReport.HazardCategories))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                              string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                              , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardCategories) + Environment.NewLine;
                    }

                    if (string.IsNullOrEmpty(uaucReport.HazardType))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                               string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                               , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardType) + Environment.NewLine;
                    }
                    else
                    {
                        switch (uaucReport.HazardType.Trim())
                        {
                            case Constant.UAUC.HazardClassification.UnsafeAct:
                                {
                                    uaucReport.ObservationTypeItem.IsUnsafeAct = true;
                                    uaucReport.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.UnsafeAct;
                                    break;
                                }
                            case Constant.UAUC.HazardClassification.UnsafeCondition:
                                {
                                    uaucReport.ObservationTypeItem.IsUnsafeCondition = true;
                                    uaucReport.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.UnsafeCondition;
                                    break;
                                }
                            default:
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                               string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit
                                                               , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardType) + Environment.NewLine;
                                break;
                        }
                    }
                }

                if (string.IsNullOrEmpty(uaucReport.Company))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                           , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Company) + Environment.NewLine;
                }

                if (string.IsNullOrEmpty(uaucReport.Status))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                           , Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Status) + Environment.NewLine;
                }
                else
                {
                    var lstStatus = new List<string>() { Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open };

                    if (!lstStatus.Contains(uaucReport.Status))
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                               string.Format("{0} and {1} are not compatible.", Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Status, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition)
                                                               + Environment.NewLine;
                }

                //check [ObservationDateTime] not empty
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              CheckDate(uaucReport.ObservationDate, "Observation date and time");

                //check [Observation] not empty Max length: 255
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                             GreaterThanLength5(uaucReport.DescriptionofPositiveorHazardObservations, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.DescriptionOfPositive);

                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              Maxlength250(uaucReport.DescriptionofPositiveorHazardObservations, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.DescriptionOfPositive);
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              CheckStringRequired(uaucReport.DescriptionofPositiveorHazardObservations, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.DescriptionOfPositive);

                if (string.IsNullOrEmpty(uaucReport.DescriptionofActionsTaken))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                                  Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionsTaken) +
                                                              Environment.NewLine;
                }
                else
                {
                    //check [CorrectionImmediateAction],Max length: 4000
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                      Maxlength4000(uaucReport.DescriptionofActionsTaken, Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionsTaken);
                }

                if (string.IsNullOrEmpty(uaucReport.StopWorkAuthorityUsed))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                                      Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.StopWorkAuthorityUsed) +
                                                                  Environment.NewLine;
                }
                else
                {
                    if (uaucReport.StopWorkAuthorityUsed.ToLower() == "Yes".ToLower() || uaucReport.StopWorkAuthorityUsed.ToLower() == "True".ToLower())
                        uaucReport.StopWorkAuthorityUsed = "Yes";
                    else
                        uaucReport.StopWorkAuthorityUsed = "No";
                }

                return uaucReport;
            }
            catch (Exception e)
            {

                throw;
            }

        }
        public void ValidateChecklist(List<ImportItemSapuraEnergyData> lstBatchLoad, Guid opuId)
        {
            var lstObservatioType = new List<string>
                {
                    Constant.UAUC.HazardClassification.UnsafeAct,
                    Constant.UAUC.HazardClassification.UnsafeCondition,
                    Constant.UAUC.HazardClassification.SafeAct
                };

            var checklistQuery = unitOfWork.MDCheckListRepository.GetQuery(true)
               .Where(c => lstObservatioType.Contains(c.Type) && c.NewMdEnterpriseId == opuId)
               .OrderBy(c => c.Name)
               .Select(x => new
               {
                   x.Id,
                   ChecklistName = x.Name,
                   x.ParentId,
                   ParentChecklistName = x.Parent.Name,
                   x.Type,
                   x.VelestoCategory,
                   x.SapuraEnergyCategory,
               }).ToList()
               .Select(x => new CheckListViewModel
               {
                   Id = x.Id,
                   CheckList = x.ChecklistName,
                   ParentId = x.ParentId,
                   ParentName = x.ParentChecklistName,
                   Type = x.Type,
                   ListSapuraCategory = !string.IsNullOrEmpty(x.SapuraEnergyCategory) ? x.SapuraEnergyCategory.Split(';').ToList() : new List<string>(),
               }).ToList();

            foreach (var data in lstBatchLoad)
            {
                var lstChecklist = checklistQuery.Where(x => x.Type == data.ObservationTypeItem.ObservationTypeName && x.Name.Contains("Safe observation.")).Select(x => new { x.Id, x.Name }).ToList();

                if (data.ObservationTypeItem.IsSafeAct)
                {
                    data.SafeAct = string.Join(";", lstChecklist.Select(x => x.Name).ToList());
                    data.ListChecklistId.AddRange(lstChecklist.Select(x => x.Id).ToList());
                }
                else
                {

                    var lstHazardCategory = !string.IsNullOrEmpty(data.HazardCategories) ? data.HazardCategories.Replace(" ; ", ";").Split(';').ToList() : new List<string>();

                    if (lstHazardCategory.Any())
                        lstChecklist = checklistQuery.Where(x => x.Type == data.ObservationTypeItem.ObservationTypeName
                                                                    && x.ListSapuraCategory.Intersect(lstHazardCategory).Any()).Select(x => new { x.Id, x.Name }).ToList();
                    else
                    {
                        var checklistNameTemp = string.Empty;
                        var type = string.Empty;
                        if (data.ObservationTypeItem.IsUnsafeCondition)
                        {
                            checklistNameTemp = "Procedure and/or checklist not used for performing work";
                            type = Constant.UAUC.HazardClassification.UnsafeCondition;
                        }
                        else if (data.ObservationTypeItem.IsUnsafeAct)
                        {
                            checklistNameTemp = "Lack of Safety Awareness";
                            type = Constant.UAUC.HazardClassification.UnsafeAct;
                        }

                        var checklistNames = checklistQuery.Where(x => x.CheckList.ToLower().Contains(checklistNameTemp.ToLower())
                                                                   && x.Type == type)
                                                           .Select(x => new { x.Id, x.Name })
                                                                    .ToList();
                        if (checklistNames != null)
                            lstChecklist.AddRange(checklistNames);
                    }

                    if (lstChecklist.Any())
                    {
                        if (data.ObservationTypeItem.IsUnsafeCondition)
                            data.IsUnsafeCondition = string.Join(";", lstChecklist.Select(x => x.Name).ToList());

                        if (data.ObservationTypeItem.IsUnsafeAct)
                            data.IsUnsafeAct = string.Join(";", lstChecklist.Select(x => x.Name).ToList());

                        data.ListChecklistId.AddRange(lstChecklist.Select(x => x.Id).ToList());
                    }
                    else
                    {
                        _isValidUAUCImport = true;

                        data.ErrorMessage = data.ErrorMessage +
                                                              string.Concat(Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardCategories,
                                                              " not yet mapping in checklist") + Environment.NewLine;
                    }
                }


            }
        }
        private bool ValidateHeaderColumn(List<string> checkValidTemplate)
        {
            var lstHeader = new List<string>() {
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Status,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Rig,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.RecordNo,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.WeekNo,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ObservationDate,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Age,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.PositiveorHazard,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardType,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardClass,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Observer,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Company,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.Department,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.GoodSpot,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.StopWorkAuthorityUsed,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.DescriptionOfPositive,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionsTaken,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.HazardCategories,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.ActionParty,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.CompletionDate,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameSapuraEnergy.CommentsFeedback,
            };

            foreach (var item in checkValidTemplate)
            {
                var replace = item.Replace("\n", String.Empty);
                var isMatch = lstHeader.FirstOrDefault(x => x.Equals(replace));

                if (isMatch != null)
                    continue;

                _isErrorColumn = true;
            }
            return _isErrorColumn;
        }
        private void ValidateLocation(string locationName, Guid opuId)
        {
            var isExistlocation = unitOfWork.MDLocationRepository.GetQuery().Any(l => l.Name == locationName && l.MDEnterpriseId == opuId);

            //check [Location] is not null
            if (string.IsNullOrEmpty(locationName))
            {
                throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                    , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Location));
            }
            else
            {
                if (!isExistlocation)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLocationNotInOpu
                                                       , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Location));
                }
            }
        }
        private void ValidateExtractLocation(string exactLocation)
        {
            if (string.IsNullOrEmpty(exactLocation))
            {
                throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                              Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ExactLocation));
            }

            var maxlength250 = Maxlength250(exactLocation, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ExactLocation);
            if (!string.IsNullOrEmpty(maxlength250))
                throw new ArgumentException(Constant.ErrorFromServer + maxlength250);
        }
        public string ValidateEndorse(string endorserEmail, Guid? locationId, Guid opuId)
        {
            var endorser = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(endorserEmail))
                                        .FirstOrDefault();
            if (endorser == null)
                throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit,
                                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Endorser));
            if (IsUserInEnterprise(endorser.Id) == false)
            {
                throw new ArgumentException(Constant.ErrorFromServer + string.Format(
                                            Constant.UAUC.ExcelTemplateImporting
                                                .ErrorMessagesImporting.MessErrorUserNotInEnterprise,
                                            Constant.UAUC.ExcelTemplateImporting
                                                .UaucColumnNameBatchUpload.Endorser));
            }
            else
            {
                if (IsUserRoleInEnterprise(endorser.Id, Constant.UserRole.UAUCEndorser) == false)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + string.Format(
                                                Constant.UAUC.ExcelTemplateImporting
                                                    .ErrorMessagesImporting.MessErrorUserHaveNotRole,
                                                Constant.UAUC.ExcelTemplateImporting
                                                    .UaucColumnNameBatchUpload.Endorser));
                }
                else
                {
                    if (IsEndorserInLocation(endorser.Id, locationId, opuId) == false)
                    {
                        throw new ArgumentException(Constant.ErrorFromServer + string.Format(
                          Constant.UAUC.ExcelTemplateImporting
                              .ErrorMessagesImporting
                              .MessErrorEndorserNotMappingLocation,
                          Constant.UAUC.ExcelTemplateImporting
                              .ColumnNameUpload
                              .Endorser));
                    }
                }
            }

            return endorserEmail;
        }
        public string ValidateActivity(string activityName, Guid opuId)
        {
            if (string.IsNullOrEmpty(activityName))
            {
                throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                      Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Activity));
            }
            else
            {
                // Check Activity in OPU
                var activity = unitOfWork.MDActivityRepository.GetQuery().Where(a => a.Name == activityName && a.MDEnterpriseId == opuId).FirstOrDefault();
                if (activity == null)
                {
                    throw new ArgumentException(Constant.ErrorFromServer + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit,
                      Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Activity));
                }
            }

            return activityName;
        }
        private List<Row> RemoveRowNull(WorkbookPart wbp, string sheetId)
        {
            WorkbookPart workbookPart = wbp;
            List<Row> rows = null;
            Sheet sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault(s => s.Id == sheetId);
            if (sheet != null)
            {
                WorksheetPart wsp = (WorksheetPart)workbookPart.GetPartById(sheetId);
                IEnumerable<SheetData> sheetData = wsp.Worksheet.Elements<SheetData>();

                foreach (SheetData SD in sheetData)
                {
                    rows = SD.Elements<Row>()
                        .Where(r => r.Elements<Cell>().Any(ce => ce.DataType != null)
                        )
                        .ToList();
                }

            }

            return rows;
        }
        private int GetTotalRow(WorkbookPart wbp, string sheetId)
        {
            var totalRow = 0;
            WorkbookPart workbookPart = wbp;
            List<Row> rows = null;
            Sheet sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault(s => s.Id == sheetId);
            if (sheet != null)
            {
                WorksheetPart wsp = (WorksheetPart)workbookPart.GetPartById(sheetId);
                IEnumerable<SheetData> sheetData = wsp.Worksheet.Elements<SheetData>();

                foreach (SheetData SD in sheetData)
                {
                    totalRow = SD.Elements<Row>().Count();
                }

            }

            return totalRow;
        }
        private string CheckDate(string strInput, string titleName)
        {
            var isCorrectFormatDate = false;
            if (string.IsNullOrEmpty(strInput))
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField, titleName) + Environment.NewLine;
            DateTime date;

            if (DateTime.TryParseExact(strInput, Constant.DdMmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                isCorrectFormatDate = true;
            }
            else if (DateTime.TryParseExact(strInput, Constant.DateFormatDdMmmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                isCorrectFormatDate = true;
                date = date.Date;
            }
            else if (DateTime.TryParseExact(strInput, Constant.DateFormatDdMmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                isCorrectFormatDate = true;
                date = date.Date;
            }

            if (!isCorrectFormatDate)
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFormatDateCustom, titleName) + Environment.NewLine;

            if (date > DateTime.Now || date < DateTime.Now.Date.AddDays(-6))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFormatMinDateMotreThan7, titleName) + Environment.NewLine;
            }

            return string.Empty;
        }
        public string GetDatetime(string dateInput)
        {
            DateTime date;

            if (DateTime.TryParseExact(dateInput, Constant.DdMmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date.ToString("dd MMM yyyy h:mm tt");
            }
            else if (DateTime.TryParseExact(dateInput, Constant.DateFormatDdMmmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date.AddHours(17).ToString("dd MMM yyyy h:mm tt");
            }
            else if (DateTime.TryParseExact(dateInput, Constant.DateFormatDdMmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return date.AddHours(17).ToString("dd MMM yyyy h:mm tt");
            }

            return dateInput;
        }
        private string GreaterThanLength5(string strInput, string titleName)
        {
            if (!string.IsNullOrEmpty(strInput))
            {
                var listString = strInput.Split(' ').Take(6).Where(x => !string.IsNullOrEmpty(x)).ToList();

                if (listString.Count <= 5)
                {
                    return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorGreaterThanLength5, titleName) + Environment.NewLine;
                }
            }

            return string.Empty;
        }
        private string Maxlength250(string strInput, string titleName)
        {
            if (!string.IsNullOrEmpty(strInput) && (strInput.Length > 250))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMaxlength, titleName) + Environment.NewLine;
            }
            return string.Empty;
        }
        private string CheckStringRequired(string strInput, string titleName)
        {
            if (string.IsNullOrEmpty(strInput))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField, titleName) + Environment.NewLine;
            }
            return string.Empty;
        }
        private int CountWords(string text)
        {
            var countWord = 0;
            countWord = text.Count(Char.IsWhiteSpace);

            return countWord;
        }
        private string Maxlength4000(string strInput, string titleName)
        {
            if (!string.IsNullOrEmpty(strInput) && (strInput.Length > 4000))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMaxlength, titleName) + Environment.NewLine;
            }
            return string.Empty;
        }
        private bool IsEndorserInLocation(Guid endorserId, Guid? locationId, Guid opuId)
        {
            var roleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCEndorser && r.IsActive).Select(x => x.Id).FirstOrDefault();

            if (locationId.HasValue)
            {
                var roleGroupPropertyId = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                         .Where(rg => rg.RoleId == roleId && rg.MDEnterpriseId == opuId && rg.MDLocationId == locationId && rg.IsActive).Select(x => x.Id).FirstOrDefault();

                if (roleGroupPropertyId != null)
                {
                    var result = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery().Where(rgu =>
                            rgu.RoleGroupPropertyId == roleGroupPropertyId && rgu.UserId == endorserId && rgu.IsActive)
                        .FirstOrDefault();

                    if (result != null)
                        return true;
                    else
                        return false;
                }
                else
                    return false;

            }
            else
                return false;
        }
        private bool IsUserInEnterprise(Guid userId)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var result = unitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
                .Where(um => um.UserId == userId && opuId == um.MDEnterpriseId && um.IsActive).FirstOrDefault();

            if (result != null)
                return true;
            else return false;
        }
        private bool IsUserRoleInEnterprise(Guid userId, string roleName)
        {
            var result = false;
            var opuid = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var role = unitOfWork.RoleRepository.GetQuery().FirstOrDefault(x => x.Name == roleName);
            if (role != null)
            {
                var mdrolegroupIds = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                    .Where(c => c.RoleId == role.Id && c.MDEnterpriseId == opuid).Select(c => c.Id);
                result = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                    .Any(e => mdrolegroupIds.Contains(e.RoleGroupPropertyId) && e.UserId == userId);
            }

            return result;
        }

        public string GetClosureRemark(ImportItemSapuraEnergyData uaucReport)
        {
            var remark = string.Empty;
            switch (uaucReport.Status)
            {
                case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Open:
                    {
                        remark = "UAUC closure in Sapura UAUC System";
                        break;
                    }
                default:
                    break;
            }

            return remark;
        }
    }

    public class ObservationTypeSapuraModel
    {
        public string TypeName { get; set; }
        public List<string> LstData { get; set; }
    }
}
