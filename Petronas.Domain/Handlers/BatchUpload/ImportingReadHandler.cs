using Autofac;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ImportingReadHandler : BaseHandler, ICommandHandler<ImportingReadCommand, ImportingItem>
    {
        #region Declarations

        private readonly IApplicationSignInManager _signInManager;

        private bool _isErrorSheetName;
        private bool _isErrorColumn;
        private bool _isValidUAUCImport;
        private bool _isErrorFormat;
        private bool _isBlankData;

        private Guid EndorserRoleId;
        private Guid ResumptionRoleId;

        public class ImportingReadLocation
        {
            public string Name { get; set; }
            public Guid Id { get; set; }
            public string ParentName { get; set; }
        }

        public List<ImportingReadLocation> ListLocations { get; set; } = new List<ImportingReadLocation>();


        #endregion

        #region Construction

        public ImportingReadHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        #endregion

        #region Execute Async

        public async Task<ImportingItem> ExecuteAsync(ImportingReadCommand request)
        {
            EndorserRoleId = await unitOfWork.RoleRepository.GetQuery(t => t.Name == Constant.UserRole.UAUCEndorser).Select(t => t.Id).FirstOrDefaultAsync();
            ResumptionRoleId = await unitOfWork.RoleRepository.GetQuery(t => t.Name == Constant.UserRole.UAUCResumptionAuthority).Select(t => t.Id).FirstOrDefaultAsync();
            ListLocations = await unitOfWork.MDLocationRepository.GetQuery(t => t.MDEnterpriseId == _signInManager.ListSelectedOpuIds.FirstOrDefault()).Select(t => new ImportingReadLocation
            {
                Id = t.Id,
                Name = t.Name,
                ParentName = t.LocationParent.Name
            }).ToListAsync();

            ListFinding(request.fileImport, out List<ImportItem> lstBatchLoad);



            var result = new ImportingItem()
            {
                TemplateBatchImport = lstBatchLoad,
                IsErrorColumn = _isErrorColumn,
                IsErrorSheetName = _isErrorSheetName,
                IsValidUAUC = _isValidUAUCImport,
                IsErrorFormat = _isErrorFormat,
                IsBlankData = _isBlankData
            };

            return result;
        }

        #endregion

        #region Finding Methods

        private List<ImportItem> ListFinding(SpreadsheetDocument document, out List<ImportItem> lstBatchLoad)
        {
            try
            {
                lstBatchLoad = new List<ImportItem>();

                var workbookPart = document.WorkbookPart;
                var sheets = workbookPart.Workbook.Descendants<Sheet>().ToList();
                if (sheets.Count != 15)
                {
                    _isErrorFormat = true;
                    return lstBatchLoad;
                }

                var referenceSheet = sheets.FirstOrDefault(s => s.Name == "Reference Data");
                if (referenceSheet == null)
                {
                    _isErrorFormat = true;
                    return lstBatchLoad;
                }

                var reportSheet = sheets.FirstOrDefault(s => s.Name == "Report");
                if (reportSheet == null)
                {
                    _isErrorSheetName = true;
                    return lstBatchLoad;
                }

                var checklistSheet = sheets.FirstOrDefault(s => s.Name == "Checklist");
                if (checklistSheet == null)
                {
                    _isErrorSheetName = true;
                    return lstBatchLoad;
                }

                var sampleSheet = sheets.FirstOrDefault(s => s.Name == "Sample");
                if (sampleSheet == null)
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

                var checkValidTemplate = new List<string>();
                int column = numberOfColumn;
                if (column != 24)
                {
                    _isErrorColumn = true;
                    return lstBatchLoad;
                }

                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.A1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.B1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.C1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.D1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.E1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.F1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.G1));
                //checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.H1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.H1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.I1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.J1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.K1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.L1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.M1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.N1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.O1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.P1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.Q1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.R1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.S1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.T1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.U1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.V1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.W1));
                checkValidTemplate.Add(IOReader.GetCellValue(document, reportSheet, Constant.UAUC.ExcelTemplateImporting.ColumnCode.X1));

                //check template
                if (checkValidTemplate.Count > 0)
                {
                    if (!checkValidTemplate[0]
                            .Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.RegisteredUser) ||
                        !checkValidTemplate[1].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PetronasStaff) ||
                        !checkValidTemplate[2].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Reporter) ||
                        !checkValidTemplate[3].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Activity) ||
                        !checkValidTemplate[4].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Remark) ||
                        !checkValidTemplate[5].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ActivityPerformedBy) ||
                        !checkValidTemplate[6].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Company) ||
                        //!checkValidTemplate[7].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Department) ||
                        !checkValidTemplate[7].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.OracleCompany) ||
                        !checkValidTemplate[8].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Location) ||
                        !checkValidTemplate[9].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ExactLocation) ||
                        !checkValidTemplate[10].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ObsDate) ||
                        !checkValidTemplate[11].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Observation) ||
                        !checkValidTemplate[12].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.CorrectionImmediateAction) ||
                        !checkValidTemplate[13].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Endorser) ||
                        !checkValidTemplate[14].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.IsUnsafeAct) ||
                        !checkValidTemplate[15].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.IsUnsafeCondition) ||
                        !checkValidTemplate[16].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.SafeAct) ||
                        !checkValidTemplate[17].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Remarks) ||
                        !checkValidTemplate[18].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.StopWork) ||
                        !checkValidTemplate[19].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.SWACategory) ||
                        !checkValidTemplate[20].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.Level) ||
                        !checkValidTemplate[21].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PTWRelated) ||
                        !checkValidTemplate[22].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.PTWNumber) ||
                        !checkValidTemplate[23].Equals(Constant.UAUC.ExcelTemplateImporting.ColumnNameUpload.ResumptionAuthorityEmailAddress))
                    {
                        _isErrorColumn = true;
                        return lstBatchLoad;
                    }


                    List<Row> reportSheetRows = RemoveRowNull(workbookPart, reportSheet.Id);

                    var rowCount = reportSheetRows.Count();
                    if (rowCount < 2)
                    {
                        _isBlankData = true;
                        return lstBatchLoad;
                    }

                    for (int i = 2; i <= rowCount; i++)
                    {
                        var report = new ImportItem()
                        {
                            RegisteredUser = IOReader.GetCellValue(document, reportSheet, "A" + i),
                            PetronasStaff = IOReader.GetCellValue(document, reportSheet, "B" + i),
                            Reporter = IOReader.GetCellValue(document, reportSheet, "C" + i),
                            Activity = IOReader.GetCellValue(document, reportSheet, "D" + i),
                            Remark = IOReader.GetCellValue(document, reportSheet, "E" + i),
                            ActivityPerformedBy = IOReader.GetCellValue(document, reportSheet, "F" + i),
                            Company = IOReader.GetCellValue(document, reportSheet, "G" + i),
                            //Department = IOReader.GetCellValue(document, reportSheet, "H" + i),
                            OracleCompany = IOReader.GetCellValue(document, reportSheet, "H" + i),
                            Location = IOReader.GetCellValue(document, reportSheet, "I" + i),
                            ExactLocation = IOReader.GetCellValue(document, reportSheet, "J" + i),
                            ObservationDateTime = IOReader.GetCellValue(document, reportSheet, "K" + i),
                            Observation = IOReader.GetCellValue(document, reportSheet, "L" + i),
                            CorrectionImmediateAction = IOReader.GetCellValue(document, reportSheet, "M" + i),
                            Endorser = IOReader.GetCellValue(document, reportSheet, "N" + i),
                            IsUnsafeAct = IOReader.GetCellValue(document, reportSheet, "O" + i),
                            IsUnsafeCondition = IOReader.GetCellValue(document, reportSheet, "P" + i),
                            SafeAct = IOReader.GetCellValue(document, reportSheet, "Q" + i),
                            Remarks = IOReader.GetCellValue(document, reportSheet, "R" + i),
                            StopWork = IOReader.GetCellValue(document, reportSheet, "S" + i),
                            SWACategory = IOReader.GetCellValue(document, reportSheet, "T" + i),
                            Level = IOReader.GetCellValue(document, reportSheet, "U" + i),
                            PTWRelated = IOReader.GetCellValue(document, reportSheet, "V" + i),
                            PTWNumber = IOReader.GetCellValue(document, reportSheet, "W" + i),
                            ResumptionAuthority = IOReader.GetCellValue(document, reportSheet, "X" + i)
                        };
                        if (report != null)
                        {
                            report.UAUCId = Guid.NewGuid();
                            lstBatchLoad.Add(report);
                        }
                    }
                }

                lstBatchLoad = lstBatchLoad.AsEnumerable()
                    .Where(i => i.RegisteredUser != null || i.Reporter != null || i.Endorser != null).ToList();
                lstBatchLoad = ValidateUAUCReport(lstBatchLoad);
                return lstBatchLoad;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private List<ImportItem> ValidateUAUCReport(List<ImportItem> lstUAUCReport)
        {
            try
            {
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                _isValidUAUCImport = false;
                foreach (var uaucReport in lstUAUCReport)
                {
                    if (string.IsNullOrEmpty(uaucReport.RegisteredUser))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                            , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.RegisteredUser) + Environment.NewLine;
                    }

                    if (!string.IsNullOrEmpty(uaucReport.RegisteredUser) && uaucReport.RegisteredUser == "Yes")
                    {
                        //check [Reporter] is existed and not null, max length = 255
                        if (string.IsNullOrEmpty(uaucReport.Reporter))
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                      string.Format(
                                                          Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                              .MessErrorBlankField,
                                                          Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                                                              .Reporter) + Environment.NewLine;
                        }
                        else
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  Maxlength250(uaucReport.Reporter, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Reporter);

                            if (0 < CountWords(uaucReport.Reporter) && CountWords(uaucReport.Reporter) <= 5)
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                      string.Format(
                                                          Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                              .MessErrorMoreThan5Words,
                                                          Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                                                              .Reporter) + Environment.NewLine;
                            }

                            var reporter = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(uaucReport.Reporter)).FirstOrDefault();
                            if (reporter == null)
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                          string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit,
                                                              Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Reporter) +
                                                          Environment.NewLine;
                            }
                        }

                        if (string.IsNullOrEmpty(uaucReport.PetronasStaff))
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                            , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.PetronasStaff) + Environment.NewLine;
                        }
                    }


                    //check [Location] is not null
                    if (string.IsNullOrEmpty(uaucReport.Location))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                            , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Location) + Environment.NewLine;
                    }
                    else
                    {
                        if (CheckLocationExisted(uaucReport.Location, opuId) == false)
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                               string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLocationNotInOpu
                                                               , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Location) + Environment.NewLine;
                        }
                    }

                    //check [ExactLocation] Max length: 255
                    if (string.IsNullOrEmpty(uaucReport.ExactLocation))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                                      Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ExactLocation) +
                                                                  Environment.NewLine;
                    }
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  Maxlength250(uaucReport.ExactLocation, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ExactLocation);

                    //check [ObservationDateTime] not empty
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  CheckDate(uaucReport.ObservationDateTime, "Observation date and time");

                    //check [Observation] not empty Max length: 255
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  Maxlength250(uaucReport.Observation, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Observation);
                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  CheckStringRequired(uaucReport.Observation, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Observation);
                    if (!string.IsNullOrEmpty(uaucReport.Observation) && CountWords(uaucReport.Observation) < 5)
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMoreThan5Words
                                                            , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Observation) + Environment.NewLine;
                    }

                    if (string.IsNullOrEmpty(uaucReport.CorrectionImmediateAction))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                                      Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.CorrectionImmediateAction) +
                                                                  Environment.NewLine;
                    }
                    else
                    {
                        //check [CorrectionImmediateAction],Max length: 4000
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                      Maxlength4000(uaucReport.CorrectionImmediateAction, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.CorrectionImmediateAction);
                    }

                    if ((string.IsNullOrEmpty(uaucReport.IsUnsafeAct)) && (string.IsNullOrEmpty(uaucReport.SafeAct)) && (string.IsNullOrEmpty(uaucReport.IsUnsafeCondition)))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorNotExistField, "Hazard Classification") + Environment.NewLine;
                    }
                    else
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                     CheckIsSafeAct(uaucReport.SafeAct, uaucReport.IsUnsafeAct, uaucReport.IsUnsafeAct);


                    }

                    if (((!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeAct)) && (!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeCondition))) ||
                        ((!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeAct)) && (!string.IsNullOrWhiteSpace(uaucReport.SafeAct))) ||
                        ((!string.IsNullOrWhiteSpace(uaucReport.SafeAct)) && (!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeCondition))) ||
                        ((!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeAct)) && (!string.IsNullOrWhiteSpace(uaucReport.IsUnsafeCondition))) && (!string.IsNullOrWhiteSpace(uaucReport.SafeAct))
                        )
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                  string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                      .MessErrorNotSelectAtaTime) + Environment.NewLine;
                    }



                    //Check Registered User = No, this column is compulsory
                    if (!string.IsNullOrEmpty(uaucReport.RegisteredUser) && uaucReport.RegisteredUser.Equals("No", StringComparison.InvariantCultureIgnoreCase) &&
                       string.IsNullOrEmpty(uaucReport.PetronasStaff))
                    {
                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                            string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField
                                                            , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.PetronasStaff) + Environment.NewLine;
                    }

                    if (!string.IsNullOrEmpty(uaucReport.IsUnsafeAct) || !string.IsNullOrEmpty(uaucReport.IsUnsafeCondition))
                    {

                        if (uaucReport.StopWork == "Yes")
                        {

                            // Check SWA Category is null
                            if (string.IsNullOrEmpty(uaucReport.SWACategory))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.SWACategory) + Environment.NewLine;
                            }

                            // Check Level is null
                            if (string.IsNullOrEmpty(uaucReport.Level))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Level) + Environment.NewLine;
                            }
                            else
                            {
                                var enableSwaCategory = ConfigurationManager.AppSettings["EnableSwaCategory"];
                                if (!string.IsNullOrEmpty(enableSwaCategory) && enableSwaCategory == "True")
                                {
                                    // Check level is selected level 2 or level 3
                                    if (uaucReport.Level.Contains("Level 2 - Suspension of Work unit") || uaucReport.Level.Contains("Level 3 - Stop of the operation"))
                                    {
                                        // Check Resumption Authority Email Address is null
                                        if (string.IsNullOrEmpty(uaucReport.ResumptionAuthority))
                                        {
                                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                                Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ResumptionAuthorityEmailAddress) + Environment.NewLine;
                                        }
                                        else
                                        {
                                            var resumptionAuthority = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(uaucReport.ResumptionAuthority)).FirstOrDefault();
                                            if (resumptionAuthority == null)
                                            {
                                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                          string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit,
                                                              Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ResumptionAuthorityEmailAddress) +
                                                          Environment.NewLine;
                                            }
                                            else
                                            {
                                                if (IsUserRoleInEnterprise(resumptionAuthority.Id, Constant.UserRole.UAUCResumptionAuthority) == false)
                                                {
                                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                              string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorUserHaveNotRole,
                                                                                  Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ResumptionAuthorityEmailAddress) +
                                                                              Environment.NewLine;
                                                }
                                                else
                                                {
                                                    if (CheckLocationExisted(uaucReport.Location, opuId) == true)
                                                    {
                                                        if (!IsEndorserInLocation(resumptionAuthority.Id, uaucReport.Location, false))
                                                        {
                                                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                                      string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorUserHaveNotInLocation,
                                                                                          Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ResumptionAuthorityEmailAddress) +
                                                                                      Environment.NewLine;
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    //check [Endorser] not empty and [Endorser] is existed

                                    if (!string.IsNullOrEmpty(uaucReport.IsUnsafeCondition))
                                    {
                                        if (!string.IsNullOrEmpty(uaucReport.Level) && uaucReport.Level.Contains("Level 1 - Suspension of task due to UAUC"))
                                        {
                                            if (string.IsNullOrEmpty(uaucReport.Endorser))
                                            {

                                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                      string.Format(Constant.UAUC.ExcelTemplateImporting
                                                                              .ErrorMessagesImporting.MessErrorBlankField
                                                                          , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Endorser) +
                                                                      Environment.NewLine;
                                            }
                                            else
                                            {
                                                var endorser = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(uaucReport.Endorser))
                                                    .FirstOrDefault();
                                                if (endorser == null)
                                                {
                                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                              string.Format(
                                                                                  Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                                                      .MessErrorFieldExit,
                                                                                  Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                                                                                      .Endorser) + Environment.NewLine;
                                                }
                                                else
                                                {
                                                    if (IsUserInEnterprise(endorser.Id) == false)
                                                    {
                                                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                                  string.Format(
                                                                                      Constant.UAUC.ExcelTemplateImporting
                                                                                          .ErrorMessagesImporting.MessErrorUserNotInEnterprise,
                                                                                      Constant.UAUC.ExcelTemplateImporting
                                                                                          .UaucColumnNameBatchUpload.Endorser) +
                                                                                  Environment.NewLine;
                                                    }
                                                    else
                                                    {
                                                        if (IsUserRoleInEnterprise(endorser.Id, Constant.UserRole.UAUCEndorser) == false)
                                                        {
                                                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                                      string.Format(
                                                                                          Constant.UAUC.ExcelTemplateImporting
                                                                                              .ErrorMessagesImporting.MessErrorUserHaveNotRole,
                                                                                          Constant.UAUC.ExcelTemplateImporting
                                                                                              .UaucColumnNameBatchUpload.Endorser) +
                                                                                      Environment.NewLine;
                                                        }
                                                        else
                                                        {
                                                            if (IsEndorserInLocation(endorser.Id, uaucReport.Location) == false)
                                                            {
                                                                uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(
                                                                    Constant.UAUC.ExcelTemplateImporting
                                                                        .ErrorMessagesImporting
                                                                        .MessErrorEndorserNotMappingLocation,
                                                                    Constant.UAUC.ExcelTemplateImporting
                                                                        .ColumnNameUpload
                                                                        .Endorser) + Environment.NewLine;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            // Check PTW Related is null
                            if (string.IsNullOrEmpty(uaucReport.PTWRelated))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.PTWRelated) + Environment.NewLine;

                            }

                            // Check PTW Related is Yes and PTW Number is null
                            if (!string.IsNullOrEmpty(uaucReport.PTWRelated) && uaucReport.PTWRelated == "Yes")
                            {
                                if (string.IsNullOrEmpty(uaucReport.PTWNumber))
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                        string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                        Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.PTWNumber) + Environment.NewLine;
                                }
                            }

                            //check [Endorser] not empty and [Endorser] is existed

                            if (!string.IsNullOrEmpty(uaucReport.IsUnsafeCondition))
                            {
                                if (!string.IsNullOrEmpty(uaucReport.Level) && uaucReport.Level.Contains("Level 1 - Suspension of task due to UAUC"))
                                {
                                    if (string.IsNullOrEmpty(uaucReport.Endorser))
                                    {

                                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                              string.Format(Constant.UAUC.ExcelTemplateImporting
                                                                      .ErrorMessagesImporting.MessErrorBlankField
                                                                  , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Endorser) +
                                                              Environment.NewLine;
                                    }
                                    else
                                    {
                                        var endorser = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(uaucReport.Endorser))
                                            .FirstOrDefault();
                                        if (endorser == null)
                                        {
                                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                      string.Format(
                                                                          Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                                              .MessErrorFieldExit,
                                                                          Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                                                                              .Endorser) + Environment.NewLine;
                                        }
                                        else
                                        {
                                            if (IsUserInEnterprise(endorser.Id) == false)
                                            {
                                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                          string.Format(
                                                                              Constant.UAUC.ExcelTemplateImporting
                                                                                  .ErrorMessagesImporting.MessErrorUserNotInEnterprise,
                                                                              Constant.UAUC.ExcelTemplateImporting
                                                                                  .UaucColumnNameBatchUpload.Endorser) +
                                                                          Environment.NewLine;
                                            }
                                            else
                                            {
                                                if (IsUserRoleInEnterprise(endorser.Id, Constant.UserRole.UAUCEndorser) == false)
                                                {
                                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                              string.Format(
                                                                                  Constant.UAUC.ExcelTemplateImporting
                                                                                      .ErrorMessagesImporting.MessErrorUserHaveNotRole,
                                                                                  Constant.UAUC.ExcelTemplateImporting
                                                                                      .UaucColumnNameBatchUpload.Endorser) +
                                                                              Environment.NewLine;
                                                }
                                                else
                                                {
                                                    if (IsEndorserInLocation(endorser.Id, uaucReport.Location) == false)
                                                    {
                                                        uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(
                                                            Constant.UAUC.ExcelTemplateImporting
                                                                .ErrorMessagesImporting
                                                                .MessErrorEndorserNotMappingLocation,
                                                            Constant.UAUC.ExcelTemplateImporting
                                                                .ColumnNameUpload
                                                                .Endorser) + Environment.NewLine;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else if (uaucReport.StopWork == "No" || String.IsNullOrEmpty(uaucReport.StopWork))
                        {
                            if (!string.IsNullOrEmpty(uaucReport.IsUnsafeCondition))
                            {
                                if (string.IsNullOrEmpty(uaucReport.Endorser))
                                {

                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                          string.Format(Constant.UAUC.ExcelTemplateImporting
                                                                  .ErrorMessagesImporting.MessErrorBlankField
                                                              , Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Endorser) +
                                                          Environment.NewLine;
                                }
                                else
                                {
                                    var endorser = unitOfWork.UserRepository.GetQuery(u => u.Email.Equals(uaucReport.Endorser))
                                        .FirstOrDefault();
                                    if (endorser == null)
                                    {
                                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                  string.Format(
                                                                      Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                                                                          .MessErrorFieldExit,
                                                                      Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                                                                          .Endorser) + Environment.NewLine;
                                    }
                                    else
                                    {
                                        if (IsUserInEnterprise(endorser.Id) == false)
                                        {
                                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                      string.Format(
                                                                          Constant.UAUC.ExcelTemplateImporting
                                                                              .ErrorMessagesImporting.MessErrorUserNotInEnterprise,
                                                                          Constant.UAUC.ExcelTemplateImporting
                                                                              .UaucColumnNameBatchUpload.Endorser) +
                                                                      Environment.NewLine;
                                        }
                                        else
                                        {
                                            if (IsUserRoleInEnterprise(endorser.Id, Constant.UserRole.UAUCEndorser) == false)
                                            {
                                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                                                          string.Format(
                                                                              Constant.UAUC.ExcelTemplateImporting
                                                                                  .ErrorMessagesImporting.MessErrorUserHaveNotRole,
                                                                              Constant.UAUC.ExcelTemplateImporting
                                                                                  .UaucColumnNameBatchUpload.Endorser) +
                                                                          Environment.NewLine;
                                            }
                                            else
                                            {
                                                if (IsEndorserInLocation(endorser.Id, uaucReport.Location) == false)
                                                {
                                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(
                                                        Constant.UAUC.ExcelTemplateImporting
                                                            .ErrorMessagesImporting
                                                            .MessErrorEndorserNotMappingLocation,
                                                        Constant.UAUC.ExcelTemplateImporting
                                                            .ColumnNameUpload
                                                            .Endorser) + Environment.NewLine;
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }
                    }

                    // Observation Type is Unsafe Act
                    if (!string.IsNullOrEmpty(uaucReport.IsUnsafeAct))
                    {
                        // Check Activity Performed By is null
                        if (string.IsNullOrEmpty(uaucReport.ActivityPerformedBy))
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.ActivityPerformedBy) + Environment.NewLine;
                        }
                        else
                        {
                            if (uaucReport.ActivityPerformedBy == "Contractor")
                            {
                                if (string.IsNullOrEmpty(uaucReport.Company))
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Company) + Environment.NewLine;
                                }
                            }
                        }

                        // Check Activity is null
                        if (string.IsNullOrEmpty(uaucReport.Activity))
                        {
                            uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Activity) + Environment.NewLine;
                        }
                        else
                        {
                            // Check Activity in OPU
                            var activity = unitOfWork.MDActivityRepository.GetQuery().Where(a => a.Name == uaucReport.Activity && a.MDEnterpriseId == opuId).FirstOrDefault();
                            if (activity == null)
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                    string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFieldExit,
                                    Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Activity) + Environment.NewLine;
                            }
                            else
                            {
                                if (activity.Name == "Others")
                                {
                                    // Check Record Remark is null
                                    if (string.IsNullOrEmpty(uaucReport.Remark))
                                    {
                                        uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remark) + Environment.NewLine;
                                    }

                                    // Check Max Length for Remark
                                    uaucReport.ErrorMessage = Maxlength250(uaucReport.Remark, Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remark);
                                }
                            }
                        }

                        if (uaucReport.IsUnsafeAct == "Others")
                        {
                            if (string.IsNullOrEmpty(uaucReport.Remarks))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                            }
                            else
                            {
                                if (CheckContainDashes(uaucReport.Remarks) == true)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorContainDashes,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                                if (CountWords(uaucReport.Remarks) < 2)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLessThan3Words,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                            }

                        }
                    }

                    // Observation Type is Unsafe Condition
                    if (!string.IsNullOrEmpty(uaucReport.IsUnsafeCondition))
                    {

                        //if (string.IsNullOrEmpty(uaucReport.CorrectionImmediateAction))
                        //{
                        //    uaucReport.ErrorMessage = uaucReport.ErrorMessage + string.Format(
                        //                                  Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting
                        //                                      .MessErrorBlankField,
                        //                                  Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload
                        //                                      .CorrectionImmediateAction) + Environment.NewLine;
                        //}

                        var checklistName = uaucReport.IsUnsafeCondition;
                        if (checklistName.Contains(":"))
                        {
                            var checklist = checklistName
                                .Split(new[] { ":" }, StringSplitOptions.RemoveEmptyEntries);
                            checklistName = checklist[1].Trim();
                        }

                        if (checklistName == "Others")
                        {
                            if (string.IsNullOrEmpty(uaucReport.Remarks))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                            }
                            else
                            {
                                if (CheckContainDashes(uaucReport.Remarks) == true)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorContainDashes,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                                if (CountWords(uaucReport.Remarks) < 2)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLessThan3Words,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                            }

                        }

                    }

                    // Observation Type is Safe Act
                    if (!string.IsNullOrEmpty(uaucReport.SafeAct))
                    {
                        if (uaucReport.SafeAct == "Others")
                        {
                            if (string.IsNullOrEmpty(uaucReport.Remarks))
                            {
                                uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                            }
                            else
                            {
                                if (CheckContainDashes(uaucReport.Remarks) == true)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorContainDashes,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                                if (CountWords(uaucReport.Remarks) < 2)
                                {
                                    uaucReport.ErrorMessage = uaucReport.ErrorMessage +
                                           string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLessThan3Words,
                                           Constant.UAUC.ExcelTemplateImporting.UaucColumnNameBatchUpload.Remarks) + Environment.NewLine;
                                }
                            }
                        }
                    }

                    if (!string.IsNullOrEmpty(uaucReport.ErrorMessage))
                    {
                        _isValidUAUCImport = true;
                    }
                }
                return lstUAUCReport;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Private Method

        private string CheckIntegerRequired(string strInput, string titleName)
        {
            if (string.IsNullOrEmpty(strInput))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField,
                           titleName) + Environment.NewLine;
            }

            return CheckIntegerRequired(strInput, titleName);
        }

        private string CheckInteger(string strInput, string titleName)
        {
            int findingNumber;
            if (strInput.Length > 9)
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMaxlength,
                           titleName) + Environment.NewLine;
            }

            if (!int.TryParse(strInput, out findingNumber))
            {
                return string.Format(
                           Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorTypeIntegerField,
                           titleName) + Environment.NewLine;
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

        //---------------------------------Maxlength 255
        private string Maxlength250(string strInput, string titleName)
        {
            if (!string.IsNullOrEmpty(strInput) && (strInput.Length > 250))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMaxlength, titleName) + Environment.NewLine;
            }
            return string.Empty;
        }

        private string Maxlength4000(string strInput, string titleName)
        {
            if (!string.IsNullOrEmpty(strInput) && (strInput.Length > 4000))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorMaxlength, titleName) + Environment.NewLine;
            }
            return string.Empty;
        }
        //----------------------------------------------
        private string CheckDate(string strInput, string titleName)
        {
            if (string.IsNullOrEmpty(strInput))
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField, titleName) + Environment.NewLine;
            DateTime date;
            if (!DateTime.TryParseExact(strInput, Constant.DdMmYyyy, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFormatDate) + Environment.NewLine;
            }
            if (date > DateTime.Now)
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFormatDatePast) + Environment.NewLine;
            }
            if (date < DateTime.Now.Date.AddDays(-6))
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorFormatMinDatePast) + Environment.NewLine;
            }

            return string.Empty;
        }
        //---------------------------------------------------

        private bool IsUserRoleInEnterprise(Guid userId, string roleName)
        {
            var result = false;
            var opuid = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var role = roleName == Constant.UserRole.UAUCEndorser ? EndorserRoleId : ResumptionRoleId;
            if (role != null)
            {
                result = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery()
                    .Any(e => e.RoleGroupProperty.RoleId == role && e.RoleGroupProperty.MDEnterpriseId == opuid && e.UserId == userId);
            }

            return result;
        }

        private string CheckRequiredCorrectionImmediateActionStatus(string action, string actionStatus, string titleName)
        {
            var actionStatusItem = unitOfWork.EnumerationItemRepository
                .GetQuery()
                .FirstOrDefault(x => !x.Enumeration.IsDeleted
                                     && x.Enumeration.Name == Constant.UAUC.EnumerationName.CorrectionImmediateActionStatus
                                     && x.IsActive
                                     && x.Name == actionStatus);
            if (string.IsNullOrEmpty(action))
            {
                if (string.IsNullOrEmpty(actionStatus))
                {
                    return String.Empty;
                }
                else
                {
                    return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField, "Correction/Immediate Action") + Environment.NewLine;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(actionStatus) || actionStatusItem == null)
                {
                    return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorBlankField, titleName) + Environment.NewLine;
                }
                else
                {
                    return String.Empty;
                }
            }

        }

        private bool CheckLocationExisted(string locationName, Guid opuId)
        {
            var cmd = new GetLocationTreeByEnterpriseCommand
            {
                EnterpriseId = opuId,
                IsFilterForUauc = true,
                Type = "",
                UaucReportId = Guid.NewGuid()
            };

            var locationValue = locationName
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var lastLocationValue = locationValue.Last().Trim();

            var location = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == lastLocationValue && l.MDEnterpriseId == opuId).FirstOrDefault();

            if (location != null)
                return true;
            else
                return false;

        }

        private string CheckHazzardClassificationValue(string hazzardValue)
        {
            if (!string.IsNullOrEmpty(hazzardValue))
            {
                return String.Empty;
            }
            return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorNotExistField, "Hazard Classification") + Environment.NewLine;
        }

        private string CheckIsSafeAct(string value, string unsafevalue, string unsafecondValue)
        {
            if (!string.IsNullOrWhiteSpace(unsafecondValue) || !string.IsNullOrWhiteSpace(unsafevalue))
            {
                if (!string.IsNullOrEmpty(value))
                {
                    return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorIsSafeAct, "Hazard Classification") + Environment.NewLine;
                }
                return string.Empty;
            }
            return String.Empty;
        }

        private string CheckSubElementExist(string strInput)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var hasChild = unitOfWork.MDLocationRepository.GetQuery(
                ).Count(x => x.LocationParent.Name == strInput && x.IsActive
                && x.MDEnterpriseId == opuId && x.LocationParent.IsActive) > 0;
            if (hasChild)
            {
                return string.Format(Constant.UAUC.ExcelTemplateImporting.ErrorMessagesImporting.MessErrorLocation) + Environment.NewLine;
            }
            return string.Empty;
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

        private bool IsUserInEnterprise(Guid userId)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var result = unitOfWork.MDEnterpriseUserMappingRepository.GetQuery()
                .Where(um => um.UserId == userId && opuId == um.MDEnterpriseId && um.IsActive).FirstOrDefault();

            if (result != null)
                return true;
            else return false;
        }

        private bool IsEndorserInLocation(Guid endorserId, string locationName, bool checkEndorser = true)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var locationValue = locationName
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();

            var lastLocationValue = locationValue.Last().Trim();

            var firstLocationValue = locationValue.First().Trim();

            var roleId = checkEndorser ? EndorserRoleId : ResumptionRoleId;

            var locationId = ListLocations.Where(t => t.Name == lastLocationValue && t.ParentName == firstLocationValue).Select(l => l.Id).FirstOrDefault();

            if (locationId != Guid.Empty)
            {
                return unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(t => t.RoleGroupProperty.RoleId == EndorserRoleId && t.UserId == endorserId && t.RoleGroupProperty.MDLocationId == locationId).Any();

            }

            else return false;
        }

        private bool IsResumptionAuthorityInLocation(Guid resumptionAuthorityId, string locationName)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var locationValue = locationName
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var lastLocationValue = locationValue.Last().Trim();

            var locationId = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == lastLocationValue && l.MDEnterpriseId == opuId).Select(l => l.Id).FirstOrDefault();

            var roleId = ResumptionRoleId;

            var roleGroupPropertyId = unitOfWork.MDRoleGroupPropertyRepository.GetQuery()
                .Where(rg => rg.RoleId == roleId && rg.MDEnterpriseId == opuId && rg.MDLocationId == locationId && rg.IsActive).Select(x => x.Id).FirstOrDefault();

            var result = unitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery().Where(rgu =>
                    rgu.RoleGroupPropertyId == roleGroupPropertyId && rgu.UserId == resumptionAuthorityId && rgu.IsActive)
                .FirstOrDefault();

            if (result != null)
                return true;
            else return false;
        }

        private int CountWords(string text)
        {
            var countWord = 0;
            countWord = text.Count(Char.IsWhiteSpace);

            return countWord;
        }

        private bool CheckContainDashes(string text)
        {
            bool result = text.Contains("-");

            return result;
        }

        #endregion
    }
}
