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
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ImportingReadKeywordHandler : BaseHandler, ICommandHandler<ImportingReadCommand, bool>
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

        #endregion

        #region Construction

        public ImportingReadKeywordHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _userManager = userManager;
        }

        #endregion

        #region Execute Async

        public async Task<bool> ExecuteAsync(ImportingReadCommand request)
        {
            var lstBatchLoad = new List<MDKeywordsViewModel>();
            var data = ListDataFileExcel(request.fileImport, out lstBatchLoad);

            if (data.Any())
            {
                var dataGroup = data.Where(x => !string.IsNullOrEmpty(x.Name))
                        .GroupBy(x => x.Name)
                        .Select(x => new
                        {
                            Name = x.Key,
                            Childs = x.SelectMany(s => s.ListKeywordMapping).ToList(),
                        })
                        .ToList();

                foreach (var item in dataGroup)
                {
                    var mdKeyword = new Model.Entities.MasterData.MDKeyword
                    {
                        Id = Guid.NewGuid(),
                        Name = item.Name,
                        Type = null,
                        IsActive = true,
                    };

                    unitOfWork.MDKeywordRepository.Add(mdKeyword);

                    foreach (var keywordMapping in item.Childs)
                    {
                        if (!string.IsNullOrEmpty(keywordMapping.Name))
                        {
                            var mdKeywordMapping = new Model.Entities.MasterData.MDKeywordMapping
                            {
                                Id = Guid.NewGuid(),
                                Name = keywordMapping.Name,
                                MDKeywordId = mdKeyword.Id,
                                IsActive = true,
                            };

                            unitOfWork.MDKeywordMappingRepository.Add(mdKeywordMapping);
                        }
                    }
                }
                await unitOfWork.SaveChangesAsync();
            }

            return true;
        }

        #endregion

        #region Reading Excel Methods

        private List<MDKeywordsViewModel> ListDataFileExcel(SpreadsheetDocument document, out List<MDKeywordsViewModel> lstBatchLoad)
        {
            try
            {
                lstBatchLoad = new List<MDKeywordsViewModel>();

                var workbookPart = document.WorkbookPart;
                if (workbookPart == null)
                {
                    throw new ArgumentException("workbookPart is null");
                }

                var sheet = workbookPart.Workbook.Descendants<Sheet>().FirstOrDefault();

                var worksheetPart = (WorksheetPart)(workbookPart.GetPartById(sheet.Id));
                var rows = worksheetPart.Worksheet.Descendants<Row>();

                var startRow = 1;
                foreach (var row in rows)
                {
                    var lstTemp = new List<MDKeywordsViewModel>();
                    var dataChild = new MDKeywordMappingViewModel();

                    foreach (var cell in row.Descendants<Cell>())
                    {
                        var data = new MDKeywordsViewModel();

                        var colunmName = cell.CellReference;
                        var valueCell = IOReader.GetCellValue(document, cell);

                        if (valueCell != null)
                        {
                            if (colunmName == "A" + startRow)
                            {
                                var keywordMapping = lstBatchLoad.Any(x => x.Name == valueCell);

                                if (!keywordMapping)
                                    dataChild.Name = valueCell;
                            }
                            else
                            {
                                var keyword = lstBatchLoad.SelectMany(x => x.ListKeywordMapping)
                                                                       .Any(x => x.Name == valueCell);
                                if (!keyword)
                                {
                                    data.Name = valueCell;

                                    var dublicate = lstBatchLoad.Any(x => x.Name == valueCell
                                                                        && x.ListKeywordMapping.Any(s => s.Name == data.Name));
                                    if (!dublicate)
                                        data.ListKeywordMapping.Add(dataChild);

                                    lstTemp.Add(data);
                                }
                            }
                        }
                        else
                            break;

                    }

                    lstBatchLoad.AddRange(lstTemp);
                    startRow++;
                }

                return lstBatchLoad;
            }
            catch (Exception e)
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

        private bool IsEndorserInLocation(Guid endorserId, string locationName)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var locationValue = locationName
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();

            var lastLocationValue = locationValue.Last().Trim();

            var firstLocationValue = locationValue.First().Trim();

            var locationParentId = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == firstLocationValue && l.MDEnterpriseId == opuId).Select(l => l.Id).FirstOrDefault();

            if (locationParentId != null)
            {
                var locationId = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == lastLocationValue && l.LocationParentId == locationParentId && l.MDEnterpriseId == opuId).Select(l => l.Id).FirstOrDefault();

                var roleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCEndorser && r.IsActive).Select(x => x.Id).FirstOrDefault();

                if (locationId != null)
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

            else return false;
        }

        private bool IsResumptionAuthorityInLocation(Guid resumptionAuthorityId, string locationName)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var locationValue = locationName
                            .Split(new[] { ">" }, StringSplitOptions.RemoveEmptyEntries).ToList();
            var lastLocationValue = locationValue.Last().Trim();

            var locationId = unitOfWork.MDLocationRepository.GetQuery().Where(l => l.Name == lastLocationValue && l.MDEnterpriseId == opuId).Select(l => l.Id).FirstOrDefault();

            var roleId = unitOfWork.RoleRepository.GetQuery().Where(r => r.Name == Constant.UserRole.UAUCResumptionAuthority && r.IsActive).Select(x => x.Id).FirstOrDefault();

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
