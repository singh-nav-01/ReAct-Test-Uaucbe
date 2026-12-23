using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models;
using Petronas.Domain.Services.MasterData;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant.UAUC;

namespace Petronas.Domain.Handlers.BatchUpload
{
    public class ProceedImportSapuraEnergyHandler : BaseHandler, ICommandHandler<ProceedImportSapuraEnergyCommand, bool>
    {
        #region Declarations

        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly IMDLocationService _mdLocationService;
        #endregion

        public ProceedImportSapuraEnergyHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager,
            IApplicationSignInManager signInManager, IComponentContext componentContext, IMDLocationService service) : base(unitOfWork)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _componentContext = componentContext;
            _mdLocationService = service;
        }

        public async Task<bool> ExecuteAsync(ProceedImportSapuraEnergyCommand request)
        {
            try
            {
                var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();
                var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == opuId).FirstOrDefaultAsync();

                // Get Level Id
                var lstLevelName = request.LstImport.Select(x => x.Level).Distinct().ToList();

                var lstLevel = unitOfWork.EnumerationItemRepository.GetQuery(true).Where(e => lstLevelName.Contains(e.Name)).Select(e => new { e.Id, e.Name }).Distinct().ToList();

                var currentUser = await unitOfWork.UserRepository.GetQuery(x => x.Id == _signInManager.CurrentUserId).FirstOrDefaultAsync();

                var lstActiveId = request.LstImport.Select(x => x.ActivityId).Distinct().ToList();

                //Get ActivityId
                var lstActivity = unitOfWork.MDActivityRepository.GetQuery(true).Where(a => lstActiveId.Contains(a.Id) && a.MDEnterpriseId == opuId).Select(a => new { a.Id, a.Name, a.MDEnterpriseId }).ToList();

                var locationQuery = unitOfWork.MDLocationRepository.GetQuery(true);

                var lstSponsoringDepartmenteName = request.LstImport.Select(x => x.Activity).Distinct().ToList();
                // Get sponsoringDepartmentId
                var lstSponsoringDepartment = locationQuery.Where(s => lstSponsoringDepartmenteName.Contains(s.Name) && s.MDEnterpriseId == opuId).Select(a => new { a.Id, a.Name, a.MDEnterpriseId }).ToList();

                var lstLocationId = request.LstImport.Select(x => x.LocationId).ToList();

                var lstLocation = locationQuery.Where(l => l.IsActive && lstLocationId.Contains(l.Id) && l.MDEnterpriseId == opuId).Select(l => new { l.Id, l.Name }).Distinct().ToList();

                var locationByEnterprise = locationQuery.Where(x => x.IsActive && x.MDEnterpriseId == opuId).ToList();

                var lstObserverType = request.LstImport.Select(x => x.ObservationTypeItem.ObservationTypeName).Distinct().ToList();

                var checklistTemp = new List<string>();
                var lstChecklistName = request.LstImport.SelectMany(x =>
                {
                    if (!string.IsNullOrEmpty(x.IsUnsafeAct) && x.IsUnsafeAct.Contains(";"))
                        checklistTemp.AddRange(x.IsUnsafeAct.Split(';').ToList());
                    else
                        checklistTemp.Add(x.IsUnsafeAct);

                    if (!string.IsNullOrEmpty(x.IsUnsafeCondition) && x.IsUnsafeCondition.Contains(";"))
                        checklistTemp.AddRange(x.IsUnsafeCondition.Split(';').ToList());
                    else
                        checklistTemp.Add(x.IsUnsafeCondition);

                    if (!string.IsNullOrEmpty(x.SafeAct) && x.SafeAct.Contains(";"))
                        checklistTemp.AddRange(x.SafeAct.Split(';').ToList());
                    else
                        checklistTemp.Add(x.SafeAct);

                    return checklistTemp;
                }).Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();

                var lstChecklistChild = unitOfWork.MDCheckListRepository.GetQuery()
                                 .Where(c => c.NewMdEnterpriseId == opuId &&
                                                lstChecklistName.Contains(c.Name) &&
                                                lstObserverType.Contains(c.Type))
                                 .ToList();

                var lstChecklistParentId = lstChecklistChild.Select(x => x.ParentId).Distinct().ToList();
                var lstChecklistParent = unitOfWork.MDCheckListRepository.GetQuery()
                                    .Where(c => lstChecklistParentId.Contains(c.ParentId))
                                    .ToList();

                var lstUser = GetListUser(request.LstImport);

                var endorserEmail = request.LstImport.FirstOrDefault(x => !string.IsNullOrEmpty(x.Endorser))?.Endorser;
                var endorserId = new Nullable<Guid>();

                if (endorserEmail != null)
                    endorserId = (await unitOfWork.UserRepository.GetQuery(x => x.Email == endorserEmail).FirstOrDefaultAsync())?.Id;

                var resumptionAuthorityEmail = request.LstImport.FirstOrDefault(x => !string.IsNullOrEmpty(x.ResumptionAuthority))?.ResumptionAuthority;

                var resumptionAuthorityId = new Nullable<Guid>();

                if (resumptionAuthorityEmail != null)
                    resumptionAuthorityId = (await unitOfWork.UserRepository.GetQuery(x => x.Email == resumptionAuthorityEmail).FirstOrDefaultAsync())?.Id;

                var runningNumber = await unitOfWork.UAUCReportRepository.GetQuery().MaxAsync(x => x.RunningNumber);

                if (currentUser != null)
                {
                    if (endorserId.HasValue)
                    {
                        var isInRole = await _userManager.IsInRoleAsync(endorserId.Value, Constant.UserRole.UAUCEndorser);

                        if (!isInRole)
                        {
                            await UserHelper.AddUserRole(unitOfWork, endorserId.Value, Constant.UserRole.UAUCEndorser);
                        }

                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, endorserId.Value, opuId);
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork, Constant.UserRole.UAUCEndorser, endorserId.Value, opuId, false, lstLocation.FirstOrDefault()?.Id);
                    }

                    if (resumptionAuthorityId.HasValue)
                    {
                        var isInRole = await _userManager.IsInRoleAsync(resumptionAuthorityId.Value, Constant.UserRole.UAUCResumptionAuthority);

                        if (!isInRole)
                        {
                            await UserHelper.AddUserRole(unitOfWork, resumptionAuthorityId.Value, Constant.UserRole.UAUCResumptionAuthority);
                        }

                        await UserHelper.AddEnterpriseUserMapping(unitOfWork, resumptionAuthorityId.Value, opuId);
                        await UserHelper.AddRoleGroupPropertyUserMappingLocation(unitOfWork, Constant.UserRole.UAUCResumptionAuthority, resumptionAuthorityId.Value, opuId, false, lstLocation.FirstOrDefault()?.Id);
                    }

                    foreach (var updateItem in request.LstImport)
                    {
                        var endorserUser = new UserInformationViewModel();
                        if (!string.IsNullOrEmpty(updateItem.Endorser))
                        {
                            endorserUser = lstUser.Where(c => c.Email == updateItem.Endorser).Select(c => new UserInformationViewModel
                            {
                                Id = c.Id,
                                UserName = c.UserName
                            }).FirstOrDefault();
                        }

                        var levelId = lstLevel.FirstOrDefault(x => x.Name == updateItem.Level)?.Id;

                        var resumptionAuthority = new UserInformationViewModel();
                        if (!string.IsNullOrEmpty(updateItem.ResumptionAuthority))
                        {
                            resumptionAuthority = lstUser.Where(c => c.Email == updateItem.ResumptionAuthority).Select(c => new UserInformationViewModel
                            {
                                Id = c.Id,
                                UserName = c.UserName
                            }).FirstOrDefault();
                        }

                        var activityId = lstActivity.FirstOrDefault(x => x.Name.Contains(updateItem.Activity) && x.MDEnterpriseId == opuId)?.Id;

                        var sponsoringDepartmentId = lstSponsoringDepartment.FirstOrDefault(x => x.Name.Contains(updateItem.Activity) && x.MDEnterpriseId == opuId)?.Id;


                        var activityIds = new List<Guid>();

                        var observationDateTime = Convert.ToDateTime(updateItem.ObservationDateTime);

                        var locationId = lstLocation.FirstOrDefault(x => x.Id == updateItem.LocationId)?.Id;

                        var isStopWork = false;
                        if (updateItem.StopWork.ToLower() == "Yes".ToLower() || updateItem.StopWork.ToLower() == "True".ToLower())
                            isStopWork = true;

                        var uaucReport = new Petronas.Model.Entities.UAUCReport()
                        {
                            Id = Guid.NewGuid(),
                            IsSubmitOwnReport = false,
                            IsRegisteredUser = true,
                            Department = updateItem.Department,
                            SponsoringDepartmentId = sponsoringDepartmentId.HasValue ? sponsoringDepartmentId : null,
                            ObservationDateTime = observationDateTime,
                            ExactLocation = updateItem.ExactLocation,
                            Observation = updateItem.Observation,
                            HazardDescription = updateItem.HazardDescription,
                            IsNearMiss = false,
                            CorrectionImmediateAction = updateItem.CorrectionImmediateAction,
                            CorrectionImmediateActionStatusId = Guid.Empty,
                            WorkflowInstanceId = Guid.Empty,
                            HasSubmittedAllFindings = false,
                            IsProcessSafety = false,
                            StopWork = isStopWork,
                            ActionTaken = updateItem.CorrectionImmediateAction,
                            IsExternalReporter = false,
                            MDEnterpriseId = opuId,
                            IsSyncFromUhse = false,
                            LevelId = levelId.HasValue ? levelId : null,
                            PtwRelated = updateItem.PTWRelated == "Yes" ? true : false,
                            PtwNumber = updateItem.PTWNumber,
                            ResumptionAuthorityId = resumptionAuthority?.Id,
                            ActivityPerformedBy = updateItem.ActivityPerformedBy,
                            LocationId = locationId.HasValue ? locationId : null,
                            TypeOfSubmission = Constant.UAUC.SubmitReportType.SubmitOnBehalf,
                            Company = updateItem.Company,
                            Remark = updateItem.Remark,
                            Status = updateItem.Status,
                            ReporterId = _signInManager.CurrentUserId,
                            Reporter = currentUser?.DisplayName,
                            ClosureRemark = updateItem.ClosureRemark,
                        };

                        if (!string.IsNullOrEmpty(updateItem.UaucReportOtherObserverItem.UserName))
                        {
                            unitOfWork.UAUCReportOtherObserverRepository.Add(new Model.Entities.UAUC.UAUCReportOtherObserver
                            {
                                UserId = null,
                                UAUCReportId = uaucReport.Id,
                                UserName = updateItem.UaucReportOtherObserverItem.UserName,
                                DisplayName = updateItem.UaucReportOtherObserverItem.UserName,
                                IsRegisterUser = updateItem.UaucReportOtherObserverItem.IsRegisterUser
                            });
                        }

                        if (endorserUser != null && endorserUser.Id != Guid.Empty)
                        {
                            uaucReport.EndorserUserName = UserHelper.UserNameWithoutDomain(endorserUser.UserName);
                            uaucReport.EndorserUserId = endorserUser.Id;
                        }

                        if (!uaucReport.IsSubmitOwnReport)
                        {
                            uaucReport.ReporterId = _signInManager.CurrentUserId;
                            uaucReport.Reporter = updateItem.Reporter;
                            uaucReport.Department = string.Empty;
                        }

                        if (!uaucReport.IsSubmitOwnReport && !uaucReport.IsRegisteredUser)
                        {
                            uaucReport.ReporterId = null;
                            uaucReport.Reporter = updateItem.Reporter;
                        }

                        if (updateItem.ObservationTypeItem.IsUnsafeAct)
                        {
                            uaucReport.IsUnsafeAct = true;
                            uaucReport.IsUnsafeCondition = false;
                            uaucReport.IsSafeAct = false;
                            uaucReport.HazardClassification = Constant.UAUC.HazardClassification.UnsafeAct;
                           
                            uaucReport.Checklist = updateItem.IsUnsafeAct;

                            if (activityId.HasValue)
                                activityIds.Add(activityId.Value);

                            var activityNames = lstActivity.Where(x => activityIds.Contains(x.Id)).Select(x => x.Name).ToList();

                            if (activityNames.Any())
                                uaucReport.ActivityNames = ";" + string.Join(";", activityNames) + ";";
                            else
                                uaucReport.ActivityNames = null;
                        }

                        if (updateItem.ObservationTypeItem.IsUnsafeCondition)
                        {
                            uaucReport.IsUnsafeAct = false;
                            uaucReport.IsUnsafeCondition = true;
                            uaucReport.IsSafeAct = false;
                            uaucReport.HazardClassification = Constant.UAUC.HazardClassification.UnsafeCondition;
                           
                            uaucReport.Checklist = updateItem.IsUnsafeCondition;
                        }

                        if (updateItem.ObservationTypeItem.IsSafeAct)
                        {
                            uaucReport.IsUnsafeAct = false;
                            uaucReport.IsUnsafeCondition = false;
                            uaucReport.IsSafeAct = true;
                            uaucReport.HazardClassification = Constant.UAUC.HazardClassification.SafeAct;
                          
                            uaucReport.Checklist = updateItem.SafeAct;
                        }

                        // set Process Area
                        if (uaucReport.LocationId != Guid.Empty && uaucReport.LocationId != null)
                        {
                            var entityLocation = locationByEnterprise.Where(x => x.Id == uaucReport.LocationId).FirstOrDefault();
                            uaucReport.IsProcessArea = GetLocationProcessArea(locationByEnterprise, entityLocation);
                        }

                        runningNumber++;
                        uaucReport.ReportNo = GenerateRuningNumber(opu.AcronymName, uaucReport.ObservationDateTime.Value.Year, runningNumber);
                        uaucReport.RunningNumber = runningNumber;

                        //update activity
                        if (!string.IsNullOrEmpty(updateItem.IsUnsafeAct))
                        {
                            if (activityIds != null && activityIds.Any())
                            {
                                foreach (var item in activityIds)
                                {
                                    var newEntity = new Petronas.Model.Entities.UAUC.UAUCReportActivity
                                    {
                                        Id = Guid.NewGuid(),
                                        UAUCReportId = uaucReport.Id,
                                        UAUCReport = uaucReport,
                                        ActivityId = item
                                    };

                                    unitOfWork.UAUCReportActivityRepository.Add(newEntity);
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(updateItem.Remarks))
                        {
                            var parentChecklistIds = new List<Guid>();

                            foreach (var checkListId in updateItem.ListChecklistId)
                            {
                                var newEntity = new Petronas.Model.Entities.UAUCReportChecklist
                                {
                                    Id = Guid.NewGuid(),
                                    UAUCReportId = uaucReport.Id,
                                    UAUCReport = uaucReport,
                                    ChecklistId = checkListId
                                };

                                // Update ParemtId for UAUC Insight
                                var findItem = lstChecklistChild.FirstOrDefault(d => d.Id == checkListId);
                                if (findItem != null)
                                {
                                    if (findItem.ParentId != null)
                                        newEntity.ParentChecklistId = findItem.ParentId;
                                    else
                                        newEntity.ParentChecklistId = findItem.Id;

                                    if (newEntity.ParentChecklistId != null && !parentChecklistIds.Contains(newEntity.ParentChecklistId.Value))
                                        parentChecklistIds.Add(newEntity.ParentChecklistId.Value);
                                }

                                unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                            }

                            var parentChecklistNames = lstChecklistParent.Where(d => parentChecklistIds.Contains(d.Id)).Select(x => x.Name).ToList();
                            if (parentChecklistNames.Any())
                                uaucReport.ParentChecklistNames = ";" + string.Join(";", parentChecklistNames) + ";";
                            else
                                uaucReport.ParentChecklistNames = null;
                        }
                        else
                        {
                            var checkListWithRemarks = updateItem.ListChecklistId.Select(x => new CheckListWithRemarkCommand
                            {
                                Id = x,
                                RemarkOthersCheckList = updateItem.Remarks,

                            }).ToList();

                            foreach (var item in checkListWithRemarks)
                            {
                                var newEntity = new Petronas.Model.Entities.UAUCReportChecklist
                                {
                                    Id = Guid.NewGuid(),
                                    UAUCReportId = uaucReport.Id,
                                    UAUCReport = uaucReport,
                                    ChecklistId = item.Id,
                                    Remark = item.RemarkOthersCheckList
                                };


                                // Update ParemtId for UAUC Insight
                                var findItem = lstChecklistChild.FirstOrDefault(d => d.Id == item.Id);
                                if (findItem != null)
                                {
                                    if (findItem.ParentId != null)
                                        newEntity.ParentChecklistId = findItem.ParentId;
                                    else
                                        newEntity.ParentChecklistId = findItem.Id;
                                }

                                unitOfWork.UAUCReportChecklistRepository.Add(newEntity);
                            }
                        }


                        var wflState = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed;

                        var wfBase = new WorkflowConfigurationBase(_componentContext);
                        await wfBase.StateInvokedManually(
                            WorkflowConfigurationConstant.WorkflowName.UAUCReport, wflState, uaucReport.Id,
                            new WorkflowExecutionParam
                            {
                                UpdatingData = uaucReport,
                                Title = uaucReport.Observation,
                                ReferenceNo = uaucReport.ReportNo,
                                RecordId = uaucReport.Id,
                                IsIntegration = true,
                                TriggerByDisplayName = _signInManager.CurrentUserName,
                                OnPostCommandExecution = (recordId, wfCommand, state) =>
                                {
                                    uaucReport.Status = state.DisplayName;
                                    return "";
                                }
                            });
                        await unitOfWork.SaveChangesAsync();
                    }
                }
                return true;
            }
            catch (Exception e)
            {

                Console.WriteLine(e);
                return false;
            }
        }

        public string GenerateRuningNumber(string opuName, int year, int runningNumber)
        {
            return string.Format(Constant.UAUC.ReferenceNoFormat.UAUCReportNo, opuName,
                             year, runningNumber);
        }

        public List<UserModel> GetListUser(List<ImportItem> lstBatchLoad)
        {
            var lstEndorser = lstBatchLoad.Where(x => !string.IsNullOrEmpty(x.Endorser)).Select(x => x.Endorser).ToList();
            var lstReporter = lstBatchLoad.Where(x => !string.IsNullOrEmpty(x.Reporter)).Select(x => x.Reporter).ToList();
            var lstResumptionAuthority = lstBatchLoad.Where(x => !string.IsNullOrEmpty(x.ResumptionAuthority)).Select(x => x.ResumptionAuthority).ToList();

            var lstUser = unitOfWork.UserRepository.GetQuery(u => lstEndorser.Contains(u.Email)
                                                            || lstReporter.Contains(u.Email)
                                                            || lstResumptionAuthority.Contains(u.Email))
                                                .Select(x => new UserModel { Id = x.Id, Email = x.Email, UserName = x.UserName })
                                                .Distinct()
                                                .ToList();
            return lstUser;
        }

        private bool? GetLocationProcessArea(List<MDLocation> locationByEnterprise, MDLocation currentLocation)
        {
            if (currentLocation.IsProcessArea != null)
            {
                return currentLocation.IsProcessArea;
            }

            if (currentLocation.LocationParentId == null)
            {
                return null;
            }

            currentLocation = locationByEnterprise.Where(location => location.Id == currentLocation.LocationParentId).FirstOrDefault();

            return GetLocationProcessArea(locationByEnterprise, currentLocation);
        }
    }

}