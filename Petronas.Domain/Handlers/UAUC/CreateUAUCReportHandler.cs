using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class CreateUpdateUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportCreateCommand, bool>
    {
        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly ILogRequestService _logRequestService;

        public CreateUpdateUaucReportHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext, PetronasUserManager userManager,
            IApplicationSignInManager signInManager, ILogRequestService logRequestService) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _logRequestService = logRequestService;
            _userManager = userManager;
        }

        public bool Execute(UAUCReportCreateCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportCreateCommand request)
        {
            try
            {
                if (await unitOfWork.UAUCReportRepository.GetQuery().AnyAsync(c => c.Id == request.Id)) 
                    return false;

                #region Check isActive

                if (request.LocationIds?.Any() == true)
                {
                    var locationId = request.LocationIds.FirstOrDefault();
                    var isActiveLocation = unitOfWork.MDLocationRepository.GetQuery().Where(c => c.Id == locationId).Select(c => c.IsActive).FirstOrDefault();
                    if (!isActiveLocation)
                        throw new ArgumentException("The selected location has been inactive, please check again");
                }

                if (request.ChecklistIds?.Any() == true)
                {
                    var isActiveChecklist = unitOfWork.MDCheckListRepository.GetQuery().Any(c => request.ChecklistIds.Contains(c.Id) && !c.IsActive);
                    if (isActiveChecklist)
                        throw new ArgumentException("The selected checklist has been inactive, please check again");
                }

                if (request.CheckListWithRemarks?.Any() == true)
                {
                    var checkListIds = request.CheckListWithRemarks.Select(d => d.Id).ToList();
                    var isActiveChecklist = unitOfWork.MDCheckListRepository.GetQuery()
                        .Any(c => checkListIds.Contains(c.Id) && !c.IsActive);
                    if (isActiveChecklist)
                        throw new ArgumentException("The selected checklist has been inactive, please check again");
                }

                if (request.ActivityIds != null)
                {
                    var isActiveActivities = unitOfWork.MDActivityRepository.GetQuery().Any(a => request.ActivityIds.Contains(a.Id) && !a.IsActive);
                    if (isActiveActivities)
                        throw new ArgumentException("the selected acivity has been inactive, please check again");
                }

                if (request.EndorserUserId.HasValue)
                {
                    var isActiveEndorser = unitOfWork.UserRepository.GetQuery()
                        .Where(c => c.Id == request.EndorserUserId.Value).Select(c => c.IsActive).FirstOrDefault();
                    if (!isActiveEndorser)
                        throw new ArgumentException("The endorser has been inactive, please check again");
                }

                #endregion

                #region create

                var userReporter = !request.IsSubmitOwnReport && request.IsRegisteredUser
                                        ? await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager, request.ReporterId, request.UserName, request.DisplayName, request.Email, request.FirstName, request.LastName)
                                        : new UserInformationViewModel();


                string endorserUserName = null;
                if (request.EndorserUserId.HasValue)
                {
                    endorserUserName = unitOfWork.UserRepository.GetQuery()
                        .FirstOrDefault(c => c.Id == request.EndorserUserId).UserName;
                    endorserUserName = UserHelper.UserNameWithoutDomain(endorserUserName);
                }

                if (request.ObservationOnlyTime != null && request.ObservationDateTime.HasValue)
                {
                    request.ObservationDateTime = DateTimeHelper.CombineDateAndTimeToDateTime(request.ObservationDateTime.Value.ToString("MM/dd/yyyy"), request.ObservationOnlyTime);
                }

                var opuId = _signInManager.ListSelectedOpuIds.Count() == 0 && request.LocationIds.Count() > 0
                                ? unitOfWork.MDLocationRepository.GetQuery().Where(x => request.LocationIds.Contains(x.Id)).Select(x => x.MDEnterpriseId).FirstOrDefault()
                                : _signInManager.ListSelectedOpuIds.FirstOrDefault();
                var entity = new Petronas.Model.Entities.UAUCReport
                {
                    Id = request.Id,
                    IsSubmitOwnReport = request.IsSubmitOwnReport,
                    TypeOfSubmission = request.IsSubmitOwnReport
                                                    ? Constant.UAUC.SubmitReportType.SubmitOwnReport
                                                    : Constant.UAUC.SubmitReportType.SubmitOnBehalf,
                    IsRegisteredUser = request.IsRegisteredUser,
                    ObservationDateTime = request.ObservationDateTime,
                    ExactLocation = request.ExactLocation,
                    Observation = request.Observation,
                    HazardDescription = request.HazardDescription,
                    IsNearMiss = false,
                    CorrectionImmediateAction = request.CorrectionImmediateAction,
                    CorrectionImmediateActionStatusId = request.CorrectionImmediateActionStatusId,
                    EndorserUserName = endorserUserName,
                    EndorserUserId = request.EndorserUserId,
                    ResumptionAuthorityId = request.ResumptionAuthorityId,
                    EndorserResumptionDepartmentId = request.ResumptionAuthorityId.HasValue
                                                            ? request.ResumptionDepartmentId
                                                            : request.EndorserUserId.HasValue
                                                                ? request.EndorserDepartmentId
                                                                : null,
                    WorkflowInstanceId = request.WorkflowInstanceId,
                    HasSubmittedAllFindings = false,
                    IsProcessSafety = request.IsProcessSafety,
                    StopWork = request.StopWork,
                    PtwRelated = request.PtwRelated,
                    PtwNumber = request.PtwNumber,
                    ActionTaken = request.ActionTaken,
                    CompanyId = !string.IsNullOrEmpty(request.Company) ? Guid.Parse(request.Company) : (Guid?)null,
                    CompanyOid = request.CompanyOid,
                    SponsoringDepartmentId = request.SponsoringDepartmentId,
                    IsExternalReporter = false,
                    MDEnterpriseId = opuId,
                    MDSWACategoryId = request.MdSWACategoryId,
                    LevelId = request.LevelId,
                    IsSyncFromUhse = false,
                    IsFromMobile = request.IsFromMobile,
                    IsOfflineMode = request.IsOfflineMode,
                    ActivityPerformedBy = request.ActivityPerformedBy,
                    NumberOfPeopleObserved = request.NumberOfPeopleObserved,
                    Company = request.CompanyActivityPerformed,
                    IsProcessArea = request.IsProcessArea,
                    ClosureRemark = request.ClosureRemark,
                    SubDepartmentId = request.SubDepartmentId,
                    //AiscObservationSource = request.AiscObservationSource,
                    IsHighPotential = request.IsHighPotential,
                    IsResolveMySelf = request.IsResolveMySelf
                };

                if (opuId != Guid.Empty)
                {
                    entity.BuId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork, opuId, Constant.EnterpriseType.BusinessUnit);
                }

                await UserHelper.AssignUser(unitOfWork, _userManager, request.EndorserUserId, Constant.UserRole.UAUCEndorser, opuId);
                await UserHelper.AssignUser(unitOfWork, _userManager, request.ResumptionAuthorityId, Constant.UserRole.UAUCResumptionAuthority, opuId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.ResumptionAuthorityId, entity.EndorserResumptionDepartmentId, entity.MDEnterpriseId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.EndorserUserId, entity.EndorserResumptionDepartmentId, entity.MDEnterpriseId);

                if (request.LocationIds?.Any() == true)
                    entity.LocationId = request.LocationIds.FirstOrDefault();

                if (request.LocationPdtIds?.Any() == true)
                {
                    var locationPdtId = request.LocationPdtIds.FirstOrDefault();
                    entity.LocationPdtId = locationPdtId;
                    var mdEnterprisePdtId = unitOfWork.MDLocationRepository.GetQuery(t => t.Id == locationPdtId)
                        .Select(t => t.MDEnterpriseId)
                        .FirstOrDefault();
                    if (mdEnterprisePdtId != Guid.Empty)
                    {
                        entity.MDEnterprisePdtId = mdEnterprisePdtId;
                        entity.BuPdtId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork,
                            mdEnterprisePdtId, Constant.EnterpriseType.BusinessUnit);
                    }
                }

                if (request.IsSubmitOwnReport)
                {
                    entity.ReporterId = _signInManager.CurrentUserId;
                    entity.Reporter = request.Reporter;
                    var reporter = await unitOfWork.UserRepository.GetByIdAsync(_signInManager.CurrentUserId);
                    if (request.SponsoringDepartmentId.HasValue && !reporter.DepartmentId.HasValue)
                    {
                        reporter.DepartmentId = request.SponsoringDepartmentId.Value;
                    }

                    if (request.SubDepartmentId.HasValue)
                    {
                        reporter.SubDepartmentId = request.SubDepartmentId.Value;
                    }

                    unitOfWork.UserRepository.Update(reporter);
                    UaucFunctionHelper.UpdateUserDepartment(unitOfWork, reporter.Id, request.SponsoringDepartmentId, entity.MDEnterpriseId);

                    //if (string.IsNullOrEmpty(request.Department))
                    //{
                    //    if (request.SponsoringDepartmentId.HasValue)
                    //    {
                    //        var departmentName = await unitOfWork.MDLocationRepository
                    //            .GetQueryById(request.SponsoringDepartmentId.Value).Select(t => t.Name)
                    //            .FirstOrDefaultAsync();
                    //        if (departmentName != null)
                    //        {
                    //            entity.Department = departmentName;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    entity.Department = request.Department;
                    //}
                }

                if (!request.IsSubmitOwnReport && request.IsRegisteredUser)
                {
                    entity.ReporterId = userReporter.Id;
                    entity.Reporter = UserHelper.UserNameWithoutDomain(userReporter.UserName);
                    //if (string.IsNullOrEmpty(request.Department))
                    //{
                    //    var userDepartmentId = await unitOfWork.UserRepository.GetQueryById(entity.ReporterId.Value)
                    //        .Select(t => t.DepartmentId).FirstOrDefaultAsync();
                    //    if (userDepartmentId.HasValue)
                    //    {
                    //        var departmentName = await unitOfWork.MDLocationRepository
                    //            .GetQueryById(userDepartmentId.Value).Select(t => t.Name).FirstOrDefaultAsync();
                    //        if (departmentName != null)
                    //        {
                    //            entity.Department = departmentName;
                    //        }
                    //    }
                    //}
                    //else
                    //{
                    //    entity.Department = request.Department;
                    //}
                }

                if (!request.IsSubmitOwnReport && !request.IsRegisteredUser)
                {
                    entity.ReporterId = null;
                    entity.Reporter = request.Reporter;
                    if (request.OrganizationId != null)
                        entity.CompanyId = request.OrganizationId;
                }

                if (request.Remark != null)
                    entity.Remark = request.Remark;

                UpdateHazardClassifications(request.HazardClassifications, entity, request, opuId);

                var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == opuId)
                    .FirstOrDefaultAsync();

                if (request.ChecklistIds != null)
                {
                    var lstChecklistObjs = unitOfWork.MDCheckListRepository
                        .GetQuery(t => request.ChecklistIds.Contains(t.Id))
                        .Select(t => new
                        {
                            Name = t.Name,
                            ParentName = t.Parent.Name
                        })
                        .OrderBy(t => t.Name)
                        .ToList();

                    entity.Checklist = string.Join(";", lstChecklistObjs.Select(d => d.Name));
                    var listParentChecklist = lstChecklistObjs.Where(d => !string.IsNullOrEmpty(d.ParentName))
                        .Select(d => d.ParentName).Distinct().ToList();
                    entity.ParentChecklistNames = listParentChecklist?.Any() == true
                                                    ? $";{string.Join("; ", listParentChecklist)};"
                                                    : null;
                }

                if (request.CheckListWithRemarks != null)
                {
                    var lstChecklistIds = request.CheckListWithRemarks.Select(t => t.Id).ToList();
                    var lstChecklistObjs = unitOfWork.MDCheckListRepository
                        .GetQuery(t => lstChecklistIds.Contains(t.Id))
                        .Select(t => new
                        {
                            Name = t.Name,
                            ParentName = t.Parent.Name
                        })
                        .OrderBy(t => t.Name)
                        .ToList();

                    entity.Checklist = string.Join(";", lstChecklistObjs.Select(d => d.Name));
                    var listParentChecklist = lstChecklistObjs.Where(d => !string.IsNullOrEmpty(d.ParentName))
                        .Select(d => d.ParentName).Distinct().ToList();
                    entity.ParentChecklistNames = listParentChecklist.Any() ? $";{string.Join("; ", listParentChecklist)};" : null;
                }

                AutoGenerateHelper.UpdateUaucNumber(unitOfWork, opu.AcronymName, entity, opuId, opu.UhseTenantId);

                #endregion

                // Update Hazard Classification

                entity.HazardClassification = string.Join("; ", request.HazardClassifications);

                if (entity.HazardClassification == Constant.UAUC.HazardClassification.SafeObservation)
                {
                    entity.HazardClassification = Constant.UAUC.HazardClassification.SafeAct;
                }

                if (entity.ReporterId != null)
                {
                    entity.IsStaff = unitOfWork.UserRepository.GetQueryWithInactive(d => d.Id == entity.ReporterId).Any(d => d.CredentialSourceId != null);
                }

                //update checklist
                if (request.ChecklistIds?.Any() == true)
                {
                    await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, request.Id,
                        request.ChecklistIds);

                }

                if (request.CheckListWithRemarks?.Any() == true)
                    await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckListWithRemark(unitOfWork, request.Id, request.CheckListWithRemarks);

                //update activity
                if (request.ActivityIds?.Any() == true)
                {
                    await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, request.Id, request.ActivityIds);
                    var listActivityNames = unitOfWork.MDActivityRepository.GetQuery(d => request.ActivityIds.Contains(d.Id)).Select(d => d.Name).ToList();
                    if (listActivityNames.Any())
                        entity.ActivityNames = $";{string.Join("; ", listActivityNames)};";
                }

                if (request.TypeOfEmergencyResponseId.HasValue && request.TypeOfEmergencyResponseId != Guid.Empty)
                {
                    entity.TypeOfEmergencyResponseId = request.TypeOfEmergencyResponseId;
                }

                var oracleCompanyName = string.IsNullOrEmpty(request.CompanyOid)
                                        ? null
                                        : await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid)
                                                                                    .Select(d => d.Name)
                                                                                    .FirstOrDefaultAsync();
                entity.OracleCompanyName = oracleCompanyName;
                entity.Department = oracleCompanyName;

                if (request.CommandId != Guid.Empty && !string.IsNullOrEmpty(request.CompanyOid))
                {
                    var commandWorkflow = await unitOfWork.WorkflowStateCommandRepository.GetQueryById(request.CommandId)
                        .Select(d => new
                        {
                            d.InternalName,
                            d.DisplayName
                        })
                        .FirstOrDefaultAsync();
                    if (commandWorkflow?.InternalName == "Submit")
                    {
                        var reporterEntity = await unitOfWork.UserRepository.GetByIdAsync(_signInManager.CurrentUserId);
                        if (reporterEntity != null)
                        {
                            reporterEntity.CompanyOid = request.CompanyOid;
                            reporterEntity.OracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();
                        }
                    }
                }

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.Execute(new WorkflowExecutionParam
                {
                    RecordId = entity.Id,
                    CommandId = request.CommandId,
                    UpdatingData = entity,
                    Title = entity.Observation,
                    ReferenceNo = entity.ReportNo,
                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });

                await unitOfWork.SaveChangesAsync();
                await NearRepeatHelper.SaveElement(unitOfWork, entity.Id);
                //if (entity.LocationId.HasValue && !entity.IsSafeAct && !entity.IsWFH)
                //{
                //    await Task.Run(() => NearRepeatHelper.UpdateNearRepeat(unitOfWork, entity.LocationId.Value));
                //}

                return true;
            }
            catch (Exception ex)
            {
                await _logRequestService.Log(request, ex);
                return await unitOfWork.UAUCReportRepository.GetQueryById(request.Id).AnyAsync();
            }
        }

        private void UpdateHazardClassifications(List<string> hazardClassifications, UAUCReport entity, UAUCReportCreateCommand request, Guid opuId)
        {
            var hazardClassification = hazardClassifications?.FirstOrDefault();

            if (hazardClassification == null)
                return; 

            switch (hazardClassification)
            {
                case Constant.UAUC.HazardClassification.SafeAct:

                    entity.IsUnsafeAct = false;
                    entity.IsUnsafeCondition = false;
                    entity.IsWFH = false;
                    entity.IsSafeAct = true;
                    break;

                case Constant.UAUC.HazardClassification.SafeObservation:

                    entity.IsUnsafeAct = false;
                    entity.IsUnsafeCondition = false;
                    entity.IsWFH = false;
                    entity.IsSafeAct = true;
                    break;

                case Constant.UAUC.HazardClassification.UnsafeAct:

                    entity.IsUnsafeCondition = false;
                    entity.IsSafeAct = false;
                    entity.IsWFH = false;
                    entity.IsUnsafeAct = true;
                    break;

                case Constant.UAUC.HazardClassification.UnsafeCondition:

                    entity.IsUnsafeAct = false;
                    entity.IsSafeAct = false;
                    entity.IsWFH = false;
                    entity.IsUnsafeCondition = true;
                    break;

                case Constant.UAUC.HazardClassification.WorkFromHome:

                    entity.IsUnsafeAct = false;
                    entity.IsUnsafeCondition = false;
                    entity.IsSafeAct = false;
                    entity.IsWFH = true;

                    var locationHome = unitOfWork.MDLocationRepository.GetQuery()
                        .Where(l => l.Name == "Home" && l.MDEnterpriseId == opuId).FirstOrDefault();

                    if (locationHome != null)
                        entity.LocationId = locationHome.Id;

                    break;

                case Constant.UAUC.HazardClassification.NearMiss:
                    entity.IsNearMiss = true;
                    entity.InvestigationRootCause = request.InvestigationRootCause;

                    foreach (var item in request.InvestigationDetail)
                    {
                        unitOfWork.UAUCInvestigationRepository.Add(new Petronas.Model.Entities.UAUCInvestigation
                        {
                            UAUCReportId = entity.Id,
                            Question = item.Question,
                            Answer = item.Answer,
                            Order = item.Order,
                        });
                    }

                    unitOfWork.UAUCRootCauseCategoryRepository.Add(new Petronas.Model.Entities.UAUCRootCauseCategory
                        {
                            UAUCReportId = entity.Id,
                            RootCause = request.RootCauseCategory.RootCause,
                            OthersRootCause = request.RootCauseCategory.OthersRootCause
                        });

                    break;

                default:
                    break;
            }
        }
    }
}
