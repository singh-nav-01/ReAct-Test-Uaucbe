using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Constants;
using Petronas.Domain.Enums;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.BatchUpload;
using Petronas.Domain.ViewModel.Common;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class GenerateChecklistHandler : BaseHandler, ICommandHandler<GenerateChecklistCommand, UAUCReportWithChecklistViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;

        public GenerateChecklistHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<UAUCReportWithChecklistViewModel> ExecuteAsync(GenerateChecklistCommand request)
        {
            // Get template file location
            string usersExportFilePath = ConfigurationManager.AppSettings.Get(Constant.Configuration.UAUCReportWithChecklistTemplatePath);

            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (string.IsNullOrEmpty(usersExportFilePath))
                throw new Exception("No UAUC Report Template With Checklist file is found");

            var usersExportAbsoluteUrl = HttpContext.Current.Server.MapPath(usersExportFilePath);
            if (!File.Exists(usersExportAbsoluteUrl))
                throw new Exception("No UAUC Report Template With Checklist file is found");

            using (var fileStream = File.OpenRead(usersExportAbsoluteUrl))
            using (var memoryStream = new MemoryStream())
            {
                fileStream.CopyTo(memoryStream);
                memoryStream.Seek(0, SeekOrigin.Begin);
                var bytes = memoryStream.ToArray();

                bytes = await PrepareMasterData(memoryStream, opuId, request.LocationIds);

                var exportUsersTemplateResult = new UAUCReportWithChecklistViewModel();
                exportUsersTemplateResult.Content = bytes;
                exportUsersTemplateResult.FileName = Path.GetFileName(usersExportAbsoluteUrl);

                return exportUsersTemplateResult;
            }
        }

        protected virtual async Task<byte[]> PrepareMasterData(MemoryStream memoryStream, Guid opuId, List<Guid> locationIds)
        {
            using (var xlWorkbook = new XLWorkbook(memoryStream))
            using (var designatedMemoryStream = new MemoryStream())
            {
                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.YesNoSelect, out var yesNoWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.YesNoSelect);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.ObservationType, out var observationTypeWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.ObservationType);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.Activity, out var activityWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.Activity);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.ActivityPerformedBy, out var activityPerformedByWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.ActivityPerformedBy);
                }

                //if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.Department, out var departmentWorksheet))
                //{
                //    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.Department);
                //}

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.OracleCompany, out var oracleCompanyWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.OracleCompany);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.UnsafeAct, out var unsafeActWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.UnsafeAct);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.UnsafeCondition, out var unsafeConditionWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.UnsafeCondition);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.SafeAct, out var safeActWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.SafeAct);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.SWACategory, out var swaCategoryWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.SWACategory);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.Level, out var levelWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.Level);
                }

                if (!xlWorkbook.TryGetWorksheet(UAUCReportWithChecklistSheetNameContant.Location, out var locationWorksheet))
                {
                    xlWorkbook.AddWorksheet(UAUCReportWithChecklistSheetNameContant.Location);
                }

                yesNoWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.YesNoSelect);
                observationTypeWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.ObservationType);
                activityWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.Activity);
                activityPerformedByWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.ActivityPerformedBy);
                //departmentWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.Department);
                oracleCompanyWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.OracleCompany);
                unsafeActWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.UnsafeAct);
                unsafeConditionWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.UnsafeCondition);
                safeActWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.SafeAct);
                swaCategoryWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.SWACategory);
                levelWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.Level);
                locationWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.Location);

                var reportWorksheet = xlWorkbook.Worksheet(UAUCReportWithChecklistSheetNameContant.Report);

                var dbContext = new PetronasDbContext();
                IPetronasUnitOfWork unitOfWork = new PetronasUnitOfWork(null, dbContext, null);

                var query = unitOfWork.MDCheckListRepository.GetQuery().Where(c =>
                    c.Type != null && c.IsActive && (!c.ParentId.HasValue || (c.Parent != null && c.Parent.IsActive)));
                var lstCheckListByEnterprise = await UaucReportCheckListHelper.GetCheckListByEnterprise(unitOfWork, _signInManager, query, opuId, true);
                var listCheckList = new List<MDCheckList>();
                foreach (var checklist in lstCheckListByEnterprise)
                {
                    var mdChecklist = new MDCheckList();
                    mdChecklist.Id = checklist.Id;
                    mdChecklist.Name = checklist.Name;
                    mdChecklist.Description = checklist.Description;
                    mdChecklist.IsActive = checklist.IsActive;
                    mdChecklist.MDEnterpriseId = checklist.MDEnterpriseId;
                    mdChecklist.ParentId = checklist.ParentId;
                    mdChecklist.Type = checklist.Type;
                    mdChecklist.Parent = new MDCheckList()
                    {
                        Name = checklist.ParentName
                    };
                    listCheckList.Add(mdChecklist);
                }

                var unSafeActCheckListLevel2 = listCheckList.Where(u => u.Type == "Unsafe Act")
                    .GroupBy(a => a.Name)
                    .Select(a => a.FirstOrDefault())
                    .OrderBy(a => a.Name)
                    .Select(a => a.Name).ToList();
                var safeActCheckListLevel2 =
                    listCheckList.Where(u => u.Type == "Safe Act")
                    .GroupBy(a => a.Name)
                    .Select(a => a.FirstOrDefault())
                    .OrderBy(a => a.Name)
                    .Select(a => a.Name)
                    .ToList();
                var unSafeConCheckListLv2 =
                    listCheckList.Where(u => u.Type == "Unsafe Condition")
                    .GroupBy(a => a.Name)
                    .Select(a => a.FirstOrDefault())
                    .OrderBy(a => a.Name)
                    .Select(a => a.Name)
                    .ToList();

                //var listDepartment = await unitOfWork.MDLocationRepository.GetQuery().Where(l =>
                //        l.IsActive && l.LocationType.Name.Equals(Constant.LocationType.Department,
                //            StringComparison.InvariantCultureIgnoreCase) && l.MDEnterpriseId == opuId)
                //    .GroupBy(l => l.Name)
                //    .Select(t => t.FirstOrDefault())
                //    .OrderBy(l => l.Name)
                //    .Select(l => l.Name).ToList();

                var oracleCompanieNames = await unitOfWork.OracleCompanyRepository.GetQuery()
                    .OrderBy(d => d.Name)
                    .Select(d => d.Name)
                    .ToListAsync();

                var listCompany = await unitOfWork.MDOrganizationRepository.GetQuery(true)
                    .Where(o => o.MDEnterpriseId == opuId && o.OrganizationStatus == Constant.STATUS_ACTIVE)
                    .GroupBy(o => o.Name)
                    .Select(o => o.FirstOrDefault())
                    .OrderBy(o => o.Name)
                    .Select(o => o.Name)
                    .ToListAsync();

                var listSwaCategory = await unitOfWork.MDSWACategoryRepository.GetQuery().Where(sc => sc.IsActive).Select(x => x.Name).ToListAsync();

                var listActivity = await unitOfWork.MDActivityRepository.GetQuery(true).Where(a => a.MDEnterpriseId == opuId)
                    .GroupBy(a => a.Name)
                    .Select(a => a.FirstOrDefault())
                    .OrderBy(a => a.Name)
                    .Select(a => a.Name)
                    .ToListAsync();

                var enumLevelId = await unitOfWork.EnumerationRepository.GetQuery()
                    .Where(e => e.Name == Constant.Enumeration.Level).Select(x => x.Id).FirstOrDefaultAsync();

                var listLevel = await unitOfWork.EnumerationItemRepository.GetQuery(e => e.Enumeration.Name == Constant.Enumeration.Level)
                    .GroupBy(e => e.Name)
                    .Select(e => e.FirstOrDefault())
                    .OrderBy(x => x.Name)
                    .Select(e => e.Name)
                    .ToListAsync();

                var observationTypes = new List<string>()
                {
                    "Unsafe Act", "Unsafe Condition", "Safe Act"
                };

                var yesNoSelet = new List<string>()
                {
                    "Yes", "No"
                };

                var listActivityPerformedBy = new List<string>()
                {
                    "Employee", "Contractor", "Visitor/External"
                };

                var parentIds = await unitOfWork.MDLocationRepository.GetQuery(t => t.LocationParentId.HasValue && t.IsActive).Select(t => t.LocationParentId).ToListAsync();
                parentIds = parentIds.Distinct().ToList();
                var lstLastLocations = await unitOfWork.MDLocationRepository.GetQuery(t => locationIds.Contains(t.Id) && !parentIds.Contains(t.Id) && t.LocationParentId.HasValue).Select(m => new
                {
                    Name = m.Name,
                    ParentName = m.LocationParent.Name
                }).ToListAsync();

                var listLocation = lstLastLocations.Select(t => $"{t.ParentName} > {t.Name}");

                var rowYesNoSelect = 2;
                var rowObservationType = 2;
                var rowActivity = 2;
                var rowActivityPerformedBy = 2;
                //var rowDepartment = 2;
                var rowOracleCompany = 2;
                var rowUnsafeAct = 2;
                var rowUnsafeCondition = 2;
                var rowSafeAct = 2;
                var rowSWACategory = 2;
                var rowLevel = 2;
                var rowLocation = 2;

                // Add Yes/No column to Yes/No sheet
                foreach (var yesNo in yesNoSelet)
                {
                    yesNoWorksheet.Cell($"A{rowYesNoSelect}").SetValue(yesNo);
                    rowYesNoSelect++;
                }

                // Add Observation Type column to Observation Type sheet
                foreach (var observationType in observationTypes)
                {
                    observationTypeWorksheet.Cell($"A{rowObservationType}").SetValue(observationType);
                    rowObservationType++;
                }

                // Add Activity column to Activity sheet
                foreach (var activity in listActivity)
                {
                    activityWorksheet.Cell($"A{rowActivity}").SetValue(activity);
                    rowActivity++;
                }

                // Add Activity Performed By column to Activity Performed By sheet
                foreach (var activityPerformedBy in listActivityPerformedBy)
                {
                    activityPerformedByWorksheet.Cell($"A{rowActivityPerformedBy}").SetValue(activityPerformedBy);
                    rowActivityPerformedBy++;
                }

                //// Add Sponsoring Department column to Sponsoring Department sheet
                //foreach (var department in listDepartment)
                //{
                //    departmentWorksheet.Cell($"A{rowDepartment}").SetValue(department);
                //    rowDepartment++;
                //}

                // Add Orga Company column to Orga Company sheet
                foreach (var orgaCompanieName in oracleCompanieNames)
                {
                    oracleCompanyWorksheet.Cell($"A{rowOracleCompany}").SetValue(orgaCompanieName);
                    rowOracleCompany++;
                }

                // Add Unsafe Act column to Unsafe Act sheet
                foreach (var unsafeAct in unSafeActCheckListLevel2)
                {
                    unsafeActWorksheet.Cell($"A{rowUnsafeAct}").SetValue(unsafeAct);
                    rowUnsafeAct++;
                }

                // Add Unsafe Condition column to Unsafe Condition sheet
                foreach (var unsafeCondition in unSafeConCheckListLv2)
                {
                    unsafeConditionWorksheet.Cell($"A{rowUnsafeCondition}").SetValue(unsafeCondition);
                    rowUnsafeCondition++;
                }

                // Add Safe Act column to Safe Act sheet
                foreach (var safeAct in safeActCheckListLevel2)
                {
                    safeActWorksheet.Cell($"A{rowSafeAct}").SetValue(safeAct);
                    rowSafeAct++;
                }

                // Add SWA Category column to SWA Categoty sheet
                foreach (var swaCategory in listSwaCategory)
                {
                    swaCategoryWorksheet.Cell($"A{rowSWACategory}").SetValue(swaCategory);
                    rowSWACategory++;
                }

                // Add Level column to Level sheet
                foreach (var level in listLevel)
                {
                    levelWorksheet.Cell($"A{rowLevel}").SetValue(level);
                    rowLevel++;
                }

                // Add Location column to Location sheet
                foreach (var location in listLocation)
                {
                    locationWorksheet.Cell($"A{rowLocation}").SetValue(location);
                    rowLocation++;
                }

                // Yes/No worksheet
                var registeredUserValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.RegisteredUser).SetDataValidation();
                registeredUserValidation.AllowedValues = XLAllowedValues.List;
                registeredUserValidation.InCellDropdown = true;
                registeredUserValidation.List(yesNoWorksheet.Range("A2", $"A{rowYesNoSelect}"));

                var staffValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Staff).SetDataValidation();
                staffValidation.AllowedValues = XLAllowedValues.List;
                staffValidation.InCellDropdown = true;
                staffValidation.List(yesNoWorksheet.Range("A2", $"A{rowYesNoSelect}"));

                var stopWorkValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.StopWork).SetDataValidation();
                stopWorkValidation.AllowedValues = XLAllowedValues.List;
                stopWorkValidation.InCellDropdown = true;
                stopWorkValidation.List(yesNoWorksheet.Range("A2", $"A{rowYesNoSelect}"));

                var ptwRelatedValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.PTWRelated).SetDataValidation();
                ptwRelatedValidation.AllowedValues = XLAllowedValues.List;
                ptwRelatedValidation.InCellDropdown = true;
                ptwRelatedValidation.List(yesNoWorksheet.Range("A2", $"A{rowYesNoSelect}"));

                // Activity Worksheet
                var activityValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Activity).SetDataValidation();
                activityValidation.AllowedValues = XLAllowedValues.List;
                activityValidation.InCellDropdown = true;
                activityValidation.List(activityWorksheet.Range("A2", $"A{rowActivity}"));

                // Activity Performed By Worksheet
                var activityPerformedByValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.ActivityPerformedBy).SetDataValidation();
                activityPerformedByValidation.AllowedValues = XLAllowedValues.List;
                activityPerformedByValidation.InCellDropdown = true;
                activityPerformedByValidation.List(activityPerformedByWorksheet.Range("A2", $"A{rowActivityPerformedBy}"));

                //// Department By Worksheet
                //var departmentValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Department).SetDataValidation();
                //departmentValidation.AllowedValues = XLAllowedValues.List;
                //departmentValidation.InCellDropdown = true;
                //departmentValidation.List(departmentWorksheet.Range("A2", $"A{rowDepartment}"));

                //// Sponsoring Department
                //var sponsoringDepartmentValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.SponsoringDepartment).SetDataValidation();
                //sponsoringDepartmentValidation.AllowedValues = XLAllowedValues.List;
                //sponsoringDepartmentValidation.InCellDropdown = true;
                //sponsoringDepartmentValidation.List(departmentWorksheet.Range("A2", $"A{rowDepartment}"));

                // Oracle Company
                var sponsoringDepartmentValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.CompanyDepartment).SetDataValidation();
                sponsoringDepartmentValidation.AllowedValues = XLAllowedValues.List;
                sponsoringDepartmentValidation.InCellDropdown = true;
                sponsoringDepartmentValidation.List(oracleCompanyWorksheet.Range("A2", $"A{rowOracleCompany}"));

                // Unsafe Act Worksheet
                var unsafeActValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.UnsafeAct).SetDataValidation();
                unsafeActValidation.AllowedValues = XLAllowedValues.List;
                unsafeActValidation.InCellDropdown = true;
                unsafeActValidation.List(unsafeActWorksheet.Range("A2", $"A{rowUnsafeAct}"));

                // Unsafe Condition Worksheet
                var unsafeConditionValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.UnsafeCondition).SetDataValidation();
                unsafeConditionValidation.AllowedValues = XLAllowedValues.List;
                unsafeConditionValidation.InCellDropdown = true;
                unsafeConditionValidation.List(unsafeConditionWorksheet.Range("A2", $"A{rowUnsafeCondition}"));

                // Safe Act Worksheet
                if (rowSafeAct > 2)
                {
                    var safeActVaidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.SafeAct).SetDataValidation();
                    safeActVaidation.AllowedValues = XLAllowedValues.List;
                    safeActVaidation.InCellDropdown = true;
                    safeActVaidation.List(safeActWorksheet.Range("A2", $"A{rowSafeAct}"));
                }

                // SWA Category Worksheet
                var swaCategoryValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.SWACategory).SetDataValidation();
                swaCategoryValidation.AllowedValues = XLAllowedValues.List;
                swaCategoryValidation.InCellDropdown = true;
                swaCategoryValidation.List(swaCategoryWorksheet.Range("A2", $"A{rowSWACategory}"));

                // Level Worksheet
                var levelValidataion = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Level).SetDataValidation();
                levelValidataion.AllowedValues = XLAllowedValues.List;
                levelValidataion.InCellDropdown = true;
                levelValidataion.List(levelWorksheet.Range("A2", $"A{rowLevel}"));

                // Location Worksheet
                var locatoinValidation = reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Location).SetDataValidation();
                locatoinValidation.AllowedValues = XLAllowedValues.List;
                locatoinValidation.InCellDropdown = true;
                locatoinValidation.List(locationWorksheet.Range("A2", $"A{rowLocation}"));

                // set Text Format 
                reportWorksheet.Column((int)UAUCReportWithChecklistTempateCells.Observationdateandtime).Style.NumberFormat.SetNumberFormatId(49);
                // remove data validation for header 
                reportWorksheet.Range("A1", "X1").SetDataValidation().InCellDropdown = false;

                xlWorkbook.SaveAs(designatedMemoryStream);

                return designatedMemoryStream.ToArray();
            }
        }

        #region Methods

        public async Task<List<string>> GetListLocationName(GetLocationTreeByEnterpriseCommand request)
        {
            var enterpriseId = request.EnterpriseId.HasValue
                ? request.EnterpriseId.Value
                : _signInManager.ListSelectedOpuIds.FirstOrDefault();

            if (request.UaucReportId.HasValue)
            {
                var reportObj = await unitOfWork.UAUCReportRepository.GetQueryById(request.UaucReportId.Value)
                    .Select(d => new { d.MDEnterpriseId })
                    .FirstOrDefaultAsync();
                if (reportObj != null)
                {
                    enterpriseId = reportObj.MDEnterpriseId;
                }
            }

            var query = unitOfWork.MDLocationRepository.GetQuery(request.IncludeInactive)
                .Where(t => t.MDEnterpriseId == enterpriseId);

            if (request.IsFilterForUauc)
            {
                query = query.Where(t => t.IsHideForUAUC != true);
            }

            if (!string.IsNullOrEmpty(request.Type))
            {
                query = query.Where(t => t.LocationType.Name == request.Type);
            }

            var lstLocations = await query.OrderBy(t => t.Order).ThenBy(t => t.Name)
                .Select(m => new LocationMinimumTreeNodeViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    ParentId = m.LocationParentId,
                    IsProcessArea = m.IsProcessArea
                })
                .ToListAsync();

            return await GetChildLocationName(lstLocations);
        }

        private async Task<List<string>> GetChildLocationName(List<LocationMinimumTreeNodeViewModel> locations)
        {
            var locationChilds = new List<LocationMinimumTreeNodeViewModel>();
            if (locations.Any())
            {
                foreach (var location in locations)
                {
                    var countLocation = 0;
                    for (var i = 0; i < locations.Count; i++)
                    {
                        if (location.Id == locations[i].ParentId)
                        {
                            countLocation++;
                        }
                    }

                    if (countLocation == 0)
                        locationChilds.Add(location);
                }
            }

            var result = await GenerateLocationName(locationChilds, locations);
            return result;
        }

        private async Task<List<string>> GenerateLocationName(List<LocationMinimumTreeNodeViewModel> locationChilds, List<LocationMinimumTreeNodeViewModel> locations)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
            var enterprise = await unitOfWork.MDEnterpriseRepository.GetByIdAsync(opuId);
            var result = new List<string>();
            var locationString = "";

            locations.RemoveAll(l => l.ParentId == null);

            foreach (var locationChild in locationChilds)
            {
                locationString = locationString + locationChild.Name;
                var locationTemp = new LocationMinimumTreeNodeViewModel();
                locationTemp = locationChild;
                var locationRootId = locationChild.ParentId;
                //var countLocation = 0;
                foreach (var locationParent in locations)
                {
                    if (locationParent.Id == locationTemp.ParentId)
                    {
                        locationString = locationParent.Name + " > " + locationString;
                        if (CountDashes(locationString) == 1)
                        {
                            result.Add(locationString);
                            locationString = "";
                            break;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(locationString))
                {
                    result.Add(locationString);
                    locationString = "";
                }
            }

            return result;
        }

        //private List<string> GenerateLocationName(List<LocationMinimumTreeNodeViewModel> locationChilds, List<LocationMinimumTreeNodeViewModel> locations)
        //{
        //    var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
        //    var enterprise = unitOfWork.MDEnterpriseRepository.GetQuery().Where(e => e.Id == opuId).FirstOrDefault();
        //    var result = new List<string>();
        //    var locationString = "";
        //    var locationRoot = locations.Where(l => l.ParentId == null).FirstOrDefault();

        //    locations.RemoveAll(l => l.Id == locationRoot.Id && l.Name == locationRoot.Name && l.ParentId == null);

        //    foreach (var locationChild in locationChilds)
        //    {
        //        locationString = locationString + locationChild.Name;
        //        var locationTemp = new LocationMinimumTreeNodeViewModel();
        //        locationTemp = locationChild;
        //        var locationRootId = locationChild.ParentId;
        //        var countLocation = 0;
        //        do
        //        {
        //            foreach(var locationParent in locations)
        //            {
        //                if(locationParent.Id == locationTemp.ParentId && locationParent.Name != locationRoot.Name)
        //                {
        //                    locationRootId = locationParent.ParentId;
        //                    locationString = locationParent.Name + " > " + locationString;
        //                    locationTemp = locationParent;
        //                    if(CountDashes(locationString) == 2)
        //                    {
        //                        break;
        //                    }
        //                    break;
        //                }

        //                if(locationParent.Id == locationTemp.ParentId && locationParent.Name == locationRoot.Name)
        //                {
        //                    locationRootId = locationParent.ParentId;
        //                    result.Add(locationString);
        //                    locationString = "";
        //                    break;
        //                }

        //                if (locationChild.ParentId == locationRoot.Id && locationChild.Id == locationParent.Id)
        //                {
        //                    locationRootId = locationParent.ParentId;
        //                    break;
        //                }

        //                if (locationChild.ParentId != locationParent.Id)
        //                {
        //                    countLocation++;
        //                    if (countLocation == locations.Count)
        //                        locationRootId = locationRoot.Id;
        //                }
        //            }
        //        } while (locationRootId != locationRoot.Id);

        //        result.Add(locationString);
        //        locationString = "";
        //    }

        //    return result;
        //}

        private int CountDashes(string text)
        {
            return text.Count(x => x == '>');
        }

        #endregion
    }
}
