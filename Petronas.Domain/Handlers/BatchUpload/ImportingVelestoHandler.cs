using Autofac;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Models.BatchUpload;
using Petronas.Domain.ViewModel.MasterData.CheckList;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ImportingVelestoHandler : BaseHandler, ICommandHandler<ImportVelestoCommand, ImportItemVelesto>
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

        public ImportingVelestoHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager, IApplicationSignInManager signInManager) : base(unitOfWork)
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

        public async Task<ImportItemVelesto> ExecuteAsync(ImportVelestoCommand request)
        {
            var lstBatchLoad = ReadDataTemplate(request);

            var result = new ImportItemVelesto()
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

        private List<ImportItemVelestoData> ReadDataTemplate(ImportVelestoCommand request)
        {
            var lstBatchLoad = new List<ImportItemVelestoData>();
            try
            {
                var document = request.fileImport;

                var currentUser = unitOfWork.UserRepository.GetQuery(x => x.Id == _signInManager.CurrentUserId).FirstOrDefault();

                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

                var workbookPart = document.WorkbookPart;
                var sheets = workbookPart.Workbook.Descendants<Sheet>().ToList();

                var reportSheet = sheets.FirstOrDefault(s => s.Name == "Velesto");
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
                if (column != 13)
                {
                    _isErrorColumn = true;
                    return lstBatchLoad;
                }

                var startRow = 11;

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
                };

                if (checkValidTemplate.Count > 0)
                {
                    var validateHeader = ValidateHeaderColumn(checkValidTemplate);

                    if (validateHeader)
                        return lstBatchLoad;

                    var endRow = GetTotalRow(workbookPart, reportSheet.Id) + 1;

                    _totalRecords = endRow - startRow;
                    // var reportSheetRows = RemoveRowNull(workbookPart, reportSheet.Id);

                    //var rowCount = reportSheetRows.Count();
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
                        var report = new ImportItemVelestoData()
                        {
                            UAUCId = Guid.NewGuid(),

                            No = index,
                            Seq = IOReader.GetCellValue(document, reportSheet, "A" + i),
                            HazardId = IOReader.GetCellValue(document, reportSheet, "B" + i),
                            HazardDate = IOReader.GetCellValue(document, reportSheet, "C" + i),
                            Description = IOReader.GetCellValue(document, reportSheet, "D" + i),
                            ImmediateAction = IOReader.GetCellValue(document, reportSheet, "E" + i),
                            Company = IOReader.GetCellValue(document, reportSheet, "F" + i),
                            Category = IOReader.GetCellValue(document, reportSheet, "G" + i),
                            SubCategory = IOReader.GetCellValue(document, reportSheet, "H" + i),
                            IsTOFs = IOReader.GetCellValue(document, reportSheet, "I" + i),
                            StopWork = IOReader.GetCellValue(document, reportSheet, "J" + i),
                            HaveSAILINR = IOReader.GetCellValue(document, reportSheet, "K" + i),
                            Condition = IOReader.GetCellValue(document, reportSheet, "L" + i),
                            Status = IOReader.GetCellValue(document, reportSheet, "M" + i),
                        };

                        if (report != null)
                        {
                            if (string.IsNullOrEmpty(report.Seq) &&
                                string.IsNullOrEmpty(report.HazardId) &&
                                string.IsNullOrEmpty(report.HazardDate) &&
                                string.IsNullOrEmpty(report.Description) &&
                                string.IsNullOrEmpty(report.ImmediateAction) &&
                                string.IsNullOrEmpty(report.Company) &&
                                string.IsNullOrEmpty(report.Category) &&
                                string.IsNullOrEmpty(report.SubCategory) &&
                                string.IsNullOrEmpty(report.IsTOFs) &&
                                string.IsNullOrEmpty(report.StopWork) &&
                                string.IsNullOrEmpty(report.HaveSAILINR) &&
                                string.IsNullOrEmpty(report.Condition) &&
                                string.IsNullOrEmpty(report.Status)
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
                            var model = new ImportItemVelestoData()
                            {
                                UAUCId = x.UAUCId,
                                No = x.No,
                                RegisteredUser = "Yes",
                                Reporter = currentUser.Email,
                                ActivityPerformedBy = !string.IsNullOrEmpty(x.Company) ? (lstCompanyEmployee.Any(c => c.ToLower() == x.Company.ToLower())
                                                            ? EnumerationItemName.ObserverCategory.Employee
                                                            : EnumerationItemName.ObserverCategory.Contractor) : EnumerationItemName.ObserverCategory.Contractor,
                                Company = x.Company,
                                ObservationDateTime = GetDatetime(x.HazardDate),
                                Observation = x.Description,
                                CorrectionImmediateAction = x.ImmediateAction,
                                StopWork = x.StopWork,
                                Status = x.Status,
                                Level = x.StopWork == "Yes" ? Constant.Level.LevelOne : "N/A",
                                SponsoringDepartment = "Wells",
                                Remark = "N/A",
                                ObservationTypeItem = x.ObservationTypeItem,
                                Remarks = "Not Applicable",
                                Location = request.LocationName,
                                LocationId = request.LocationId,
                                Activity = activityName,
                                ActivityId = request.ActivityId,
                                ExactLocation = request.ExactLocation,
                                IsUnsafeAct = x.IsUnsafeAct,
                                IsUnsafeCondition = x.IsUnsafeCondition,
                                SafeAct = x.SafeAct,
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

        private void EndorserAndResumption(ImportItemVelestoData uaucReport, ImportVelestoCommand request)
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

        public void ValidateChecklist(List<ImportItemVelestoData> lstBatchLoad, Guid opuId)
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
                   ListVelestoCategory = !string.IsNullOrEmpty(x.VelestoCategory) ? GetListVelestoCategory(x.VelestoCategory) : new List<VelestoModel>(),
               }).ToList();

            foreach (var data in lstBatchLoad)
            {
                var lstCategory = !string.IsNullOrEmpty(data.Category) ? data.Category.Replace(" ; ", ";").Split(';').Select(x => x.Trim()).ToList() : new List<string>();

                var lstSubCategory = !string.IsNullOrEmpty(data.SubCategory) ? data.SubCategory.Replace(" ; ", ";").Split(';').Select(x => x.Trim()).ToList() : new List<string>();

                var checkList = new CheckListViewModel();
                if (!string.IsNullOrEmpty(data.ObservationTypeItem.ObservationTypeName))
                {
                    checkList = checklistQuery.Where(x => x.Type == data.ObservationTypeItem.ObservationTypeName
                                                          && x.ListVelestoCategory.Any(l => lstCategory.Contains(l.VelestoName) && l.ListSubVelestoCategory.Intersect(lstSubCategory).Any()))
                                              .FirstOrDefault();

                    if (checkList != null)
                    {
                        if (data.ObservationTypeItem.IsSafeAct)
                            data.SafeAct = checkList.Name;

                        if (data.ObservationTypeItem.IsUnsafeCondition)
                            data.IsUnsafeCondition = checkList.Name;

                        if (data.ObservationTypeItem.IsUnsafeAct)
                            data.IsUnsafeAct = checkList.Name;

                        data.ListChecklistId.Add(checkList.Id);
                    }
                }
                else
                {
                    checkList = checklistQuery.Where(x => x.ListVelestoCategory.Any(l => lstCategory.Contains(l.VelestoName) && l.ListSubVelestoCategory.Intersect(lstSubCategory).Any()))
                                              .FirstOrDefault();

                    if (checkList != null)
                    {
                        switch (checkList.Type)
                        {
                            case Constant.UAUC.HazardClassification.UnsafeAct:
                                {
                                    data.ObservationTypeItem.IsUnsafeAct = true;
                                    data.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.UnsafeAct;
                                    data.IsUnsafeAct = checkList.Name;
                                    break;
                                }
                            case Constant.UAUC.HazardClassification.UnsafeCondition:
                                {
                                    data.ObservationTypeItem.IsUnsafeCondition = true;
                                    data.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.UnsafeCondition;
                                    data.IsUnsafeCondition = checkList.Name;
                                    break;
                                }
                            case Constant.UAUC.HazardClassification.SafeAct:
                                {
                                    data.ObservationTypeItem.IsSafeAct = true;
                                    data.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.SafeAct;
                                    data.SafeAct = checkList.Name;
                                    break;
                                }
                            default:

                                break;
                        }

                        data.ListChecklistId.Add(checkList.Id);
                    }

                }

                if (checkList == null)
                {
                    _isValidUAUCImport = true;

                    data.ErrorMessage = data.ErrorMessage +
                                                           string.Concat(Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Category,
                                                           " Or ",
                                                           Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.SubCategory,
                                                           " not yet mapping in checklist") + Environment.NewLine;
                }
            }

        }
        public List<VelestoModel> GetListVelestoCategory(string velestoCategory)
        {
            var lstSapuraParse = JsonConvert.DeserializeObject<List<VelestoParseModel>>(velestoCategory);

            var lstSapura = lstSapuraParse.Select(x => new VelestoModel()
            {
                VelestoName = x.VelestoName,
                ListSubVelestoCategory = x.ListSubVelestoCategory.Split(';').ToList()
            }).ToList();

            return lstSapura;
        }
        private ImportItemVelestoData ValidateUaucReport(ImportItemVelestoData uaucReport)
        {
            try
            {
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

                if (string.IsNullOrEmpty(uaucReport.Condition))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                           , Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition) + Environment.NewLine;
                }
                else
                {
                    if (uaucReport.Condition.ToLower() == "Positive".ToLower())
                    {
                        uaucReport.ObservationTypeItem.IsSafeAct = true;
                        uaucReport.ObservationTypeItem.ObservationTypeName = Constant.UAUC.HazardClassification.SafeAct;
                    }
                    else if (uaucReport.Condition.ToLower() == "Positive BIF".ToLower())
                    {
                        // Positive BIF - get bast cheklist mapping
                        // value w get from checklist
                    }
                    else
                    {
                        switch (uaucReport.Condition.Trim())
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
                                                               , Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition) + Environment.NewLine;
                                break;
                        }
                    }
                }

                if(string.IsNullOrEmpty(uaucReport.Company))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                           , Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Company) + Environment.NewLine;
                }

                if (string.IsNullOrEmpty(uaucReport.Status))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                           , Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Status) + Environment.NewLine;
                }
                else
                {
                    var lstStatus = new List<string>() {
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Draft,
                        Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed,
                        "Pending Verification"
                    };

                    if (!lstStatus.Contains(uaucReport.Status))
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                               string.Format("{0} and {1} are not compatible.", Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Status, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition)
                                                               + Environment.NewLine;
                }

                //check [ObservationDateTime] not empty
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              CheckDate(uaucReport.HazardDate, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HazardDate);

                //check [Observation] not empty Max length: 255
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              GreaterThanLength5(uaucReport.Description, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Description);

                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              Maxlength250(uaucReport.Description, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Description);
                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                              CheckStringRequired(uaucReport.Description, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Description);

                if (string.IsNullOrEmpty(uaucReport.ImmediateAction))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(
                                                  Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                      .MessErrorBlankField,
                                                  Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto
                                                      .ImmediateAction) + Environment.NewLine;
                }
                else
                {
                    //check [CorrectionImmediateAction],Max length: 4000
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  Maxlength4000(uaucReport.ImmediateAction, Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.ImmediateAction);
                }

                if (string.IsNullOrEmpty(uaucReport.StopWork))
                {
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                                      Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.StopWork) +
                                                                  Environment.NewLine;
                }
                else
                {
                    if (uaucReport.StopWork.ToLower() == "Yes".ToLower() || uaucReport.StopWork.ToLower() == "True".ToLower())
                        uaucReport.StopWork = "Yes";
                    else
                        uaucReport.StopWork = "No";
                }

                return uaucReport;
            }
            catch (Exception e)
            {

                throw;
            }

        }
        private bool ValidateHeaderColumn(List<string> checkValidTemplate)
        {
            var lstHeader = new List<string>() {
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Seq,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HazardId,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HazardDate,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Description,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.ImmediateAction,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Company,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Category,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.SubCategory,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.IsTofs,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.StopWork,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.HaveSailInr,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Condition,
                Constant.UAUC.ExcelTemplateImporting.ColumnNameVelesto.Status,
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
        public string GetClosureRemark(ImportItemVelestoData uaucReport)
        {
            var remark = string.Empty;
            switch (uaucReport.Status)
            {
                case "Pending Verification":
                    {
                        remark = "UAUC closure in Velesto UAUC System";
                        break;
                    }
                default:
                    break;
            }

            return remark;
        }
    }

    public class CategoryVelestoModel
    {
        public string CategoryName { get; set; }
        public List<string> SubCategoryName { get; set; }
    }

    public class ObservationTypeVelestoModel
    {
        public string TypeName { get; set; }
        public List<CategoryVelestoModel> LstData { get; set; }
    }
}
