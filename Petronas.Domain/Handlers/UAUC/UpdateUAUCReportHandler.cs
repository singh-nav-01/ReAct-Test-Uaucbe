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
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class UpdateUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportUpdateCommand, bool>
    {
        private readonly PetronasUserManager _userManager;
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;
        private readonly ILogRequestService _logRequestService;

        public UpdateUaucReportHandler(IComponentContext componentContext,
            IPetronasHistoryTrackingUnitOfWork unitOfWork, PetronasUserManager userManager,
            IApplicationSignInManager signInManager, ILogRequestService logRequestService) : base(unitOfWork)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
            _logRequestService = logRequestService;
            _userManager = userManager;
        }

        public async Task<bool> ExecuteAsync(UAUCReportUpdateCommand request)
        {
            try
            {
                var entity = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.Id);
                Guid? oldLocationId = null;

                if (entity == null) return false;

                #region Check isActive

                if (request.LocationIds?.Any() == true)
                {
                    var locationId = request.LocationIds.FirstOrDefault();
                    var isActiveLocation = unitOfWork.MDLocationRepository.GetQuery().Where(c => c.Id == locationId)
                        .Select(c => c.IsActive).FirstOrDefault();
                    if (!isActiveLocation)
                    {
                        throw new ArgumentException("The selected location has been inactive, please check again");
                    }
                }

                if (request.ChecklistIds?.Any() == true)
                {
                    var isActiveChecklist = unitOfWork.MDCheckListRepository.GetQuery()
                        .Any(c => request.ChecklistIds.Contains(c.Id) && !c.IsActive);
                    if (isActiveChecklist)
                    {
                        throw new ArgumentException("The selected checklist has been inactive, please check again");
                    }
                }

                if (request.CheckListWithRemarks?.Any() == true)
                {
                    var checkListIds = request.CheckListWithRemarks.Select(d => d.Id).ToList();
                    var isActiveChecklist = unitOfWork.MDCheckListRepository.GetQuery().Any(c => checkListIds.Contains(c.Id) && !c.IsActive);
                    if (isActiveChecklist)
                    {
                        throw new ArgumentException("The selected checklist has been inactive, please check again");
                    }
                }


                if (request.ActivityIds != null)
                {
                    var isActiveActivities = unitOfWork.MDActivityRepository.GetQuery().Any(a => request.ActivityIds.Contains(a.Id) && !a.IsActive);
                    if (isActiveActivities)
                    {
                        throw new ArgumentException("the selected acivity has been inactive, please check again");
                    }
                }

                if (request.EndorserUserId.HasValue)
                {
                    var isActiveEndorser = unitOfWork.UserRepository.GetQuery().Any(c => c.Id == request.EndorserUserId.Value && c.IsActive);
                    if (!isActiveEndorser)
                    {
                        throw new ArgumentException("The endorser has been inactive, please check again");
                    }
                }

                if (request.ResumptionAuthorityId.HasValue)
                {
                    var isActiveResumptionAuthority = unitOfWork.UserRepository.GetQuery().Any(c => c.Id == request.ResumptionAuthorityId.Value && c.IsActive);
                    if (!isActiveResumptionAuthority)
                    {
                        throw new ArgumentException("The resumption authority has been inactive, please check again");
                    }
                }

                #endregion

                #region update

                var userReporter = new UserInformationViewModel();
                if (!request.IsSubmitOwnReport && request.IsRegisteredUser)
                {
                    userReporter = await UserHelper.GetOrCreateUserAd(unitOfWork, _signInManager,
                        request.ReporterId, request.UserName,
                        request.DisplayName, request.Email, request.FirstName, request.LastName);
                }

                string endorserUserName = null;
                if (request.EndorserUserId.HasValue)
                {
                    endorserUserName = unitOfWork.UserRepository.GetQuery().Where(c => c.Id == request.EndorserUserId).Select(x => x.UserName).FirstOrDefault();
                    if (!string.IsNullOrEmpty(endorserUserName) && endorserUserName.Contains(@"\"))
                    {
                        var users = endorserUserName.Split(@"\".ToCharArray(), System.StringSplitOptions.RemoveEmptyEntries);
                        if (users.Count() > 1 && users.Count() == 2)
                        {
                            endorserUserName = users[1];
                        }
                    }
                }

                if (request.ObservationOnlyTime != null && request.ObservationDateTime.HasValue)
                {
                    request.ObservationDateTime =
                        DateTimeHelper.CombineDateAndTimeToDateTime(
                            request.ObservationDateTime.Value.ToString("MM/dd/yyyy"), request.ObservationOnlyTime);
                }

                entity.IsSubmitOwnReport = request.IsSubmitOwnReport;
                entity.TypeOfSubmission = request.IsSubmitOwnReport
                    ? Constant.UAUC.SubmitReportType.SubmitOwnReport
                    : Constant.UAUC.SubmitReportType.SubmitOnBehalf;
                entity.IsRegisteredUser = request.IsRegisteredUser;
                entity.ObservationDateTime = request.ObservationDateTime.Value;
                entity.ExactLocation = request.ExactLocation;
                entity.Observation = request.Observation;
                entity.HazardDescription = request.HazardDescription;
                entity.IsNearMiss = false;
                entity.CorrectionImmediateAction = request.CorrectionImmediateAction;
                entity.CorrectionImmediateActionStatusId = request.CorrectionImmediateActionStatusId;
                entity.EndorserUserName = endorserUserName;
                entity.EndorserUserId = request.EndorserUserId;
                entity.ResumptionAuthorityId = request.ResumptionAuthorityId;
                entity.EndorserResumptionDepartmentId = request.ResumptionAuthorityId.HasValue 
                                                            ? request.ResumptionDepartmentId
                                                            : request.EndorserUserId.HasValue
                                                                ? request.EndorserDepartmentId
                                                                : entity.EndorserResumptionDepartmentId;
                entity.HasSubmittedAllFindings = false;
                entity.IsProcessSafety = request.IsProcessSafety;
                entity.StopWork = request.StopWork;
                entity.PtwRelated = request.PtwRelated;
                entity.PtwNumber = request.PtwNumber;
                entity.ActionTaken = request.ActionTaken;
                entity.CompanyId = !string.IsNullOrEmpty(request.Company)
                    ? Guid.Parse(request.Company)
                    : (Guid?)null;
                entity.SponsoringDepartmentId = request.SponsoringDepartmentId;
                entity.CompanyOid = request.CompanyOid;
                entity.IsExternalReporter = false;
                entity.MDSWACategoryId = request.MdSWACategoryId;
                entity.LevelId = request.LevelId;
                entity.NumberOfPeopleObserved = request.NumberOfPeopleObserved;
                entity.Remark = request.Remark;
                entity.IsProcessArea = request.IsProcessArea;
                entity.ActivityPerformedBy = request.ActivityPerformedBy;
                entity.Company = request.CompanyActivityPerformed;
                entity.ClosureRemark = request.ClosureRemark;
                entity.SubDepartmentId = request.SubDepartmentId;
                entity.IsHighPotential = request.IsHighPotential;
                entity.IsResolveMySelf = request.IsResolveMySelf;

                if (request.LocationImIds != null && request.LocationImIds.Any())
                {
                    entity.LocationImId = request.LocationImIds.FirstOrDefault();
                }

                if (entity.BuId == null)
                {
                    var opuId = entity.MDEnterpriseId;
                    entity.BuId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork, opuId,
                        Constant.EnterpriseType.BusinessUnit);
                }

                if (entity.StopWork == false)
                {
                    entity.LevelId = null;
                    entity.MDSWACategoryId = null;
                    entity.PtwRelated = null;
                    entity.PtwNumber = null;
                }

                await UserHelper.AssignUser(unitOfWork, _userManager, request.EndorserUserId, Constant.UserRole.UAUCEndorser, entity.MDEnterpriseId);
                await UserHelper.AssignUser(unitOfWork, _userManager, request.ResumptionAuthorityId, Constant.UserRole.UAUCResumptionAuthority, entity.MDEnterpriseId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.ResumptionAuthorityId, entity.EndorserResumptionDepartmentId, entity.MDEnterpriseId);
                UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.EndorserUserId, entity.EndorserResumptionDepartmentId, entity.MDEnterpriseId);

                if (request.IsSubmitOwnReport)
                {
                    if (!entity.ReporterId.HasValue)
                    {
                        entity.ReporterId = _signInManager.CurrentUserId;
                    }
                    entity.Reporter = request.Reporter;
                    var reporter = await unitOfWork.UserRepository.GetByIdAsync(entity.ReporterId.Value);
                    if (request.SponsoringDepartmentId.HasValue && !reporter.DepartmentId.HasValue)
                    {
                        reporter.DepartmentId = request.SponsoringDepartmentId.Value;
                    }

                    if (request.SubDepartmentId.HasValue)
                    {
                        reporter.SubDepartmentId = request.SubDepartmentId.Value;
                    }

                    unitOfWork.UserRepository.Update(reporter);
                    UaucFunctionHelper.UpdateUserDepartment(unitOfWork, entity.ReporterId, request.SponsoringDepartmentId, entity.MDEnterpriseId);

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
                    {
                        entity.CompanyId = request.OrganizationId;
                    }

                    //entity.Department = null;
                }

                if (request.LocationIds?.Any() == true)
                {
                    if (request.LocationIds.FirstOrDefault() != entity.LocationId)
                    {
                        oldLocationId = entity.LocationId;
                    }

                    entity.LocationId = request.LocationIds.FirstOrDefault();
                }

                if (request.LocationPdtIds != null && request.LocationPdtIds.Any())
                {
                    var locationPdtId = request.LocationPdtIds.FirstOrDefault();
                    entity.LocationPdtId = locationPdtId;
                    var mdEnterprisePdtId = unitOfWork.MDLocationRepository.GetQuery()
                        .Where(t => t.Id == locationPdtId).Select(t => t.MDEnterpriseId).FirstOrDefault();
                    if (mdEnterprisePdtId != Guid.Empty)
                    {
                        entity.MDEnterprisePdtId = mdEnterprisePdtId;
                        entity.BuPdtId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork,
                            mdEnterprisePdtId, Constant.EnterpriseType.BusinessUnit);
                    }
                }
                else
                {
                    entity.MDEnterprisePdtId = null;
                }

                switch (request.HazardClassifications.FirstOrDefault())
                {
                    case Constant.UAUC.HazardClassification.SafeAct:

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
                            .Where(l => l.Name == "Home" && l.MDEnterpriseId == entity.MDEnterpriseId)
                            .FirstOrDefault();

                        if (locationHome != null)
                        {
                            entity.LocationId = locationHome.Id;
                        }

                        break;

                    case Constant.UAUC.HazardClassification.NearMiss:
                        if (!entity.InvestigationRootCause.Contains(request.InvestigationRootCause))
                        {
                            var historyTrackingId = AddLogHistoryTracking(entity.Id, entity.ObjectName);
                            AddLogHistoryTrackingValue(entity.InvestigationRootCause, request.InvestigationRootCause, "Root Cause", historyTrackingId);
                        }

                        entity.InvestigationRootCause = request.InvestigationRootCause;
                        entity.IsNearMiss = true;
                        var investigationDetails = unitOfWork.UAUCInvestigationRepository.GetQuery()
                            .Where(x => x.UAUCReportId == entity.Id)
                            .ToList();

                        if (investigationDetails.Any() && request.InvestigationDetail != null)
                        {
                            foreach (var item in investigationDetails)
                            {
                                var investigation =
                                    request.InvestigationDetail.FirstOrDefault(x => x.Id == item.Id);

                                if (investigation != null)
                                {
                                    if (!item.Question.Contains(investigation.Question) || !item.Answer.Contains(investigation.Answer))
                                    {
                                        var historyTrackingId = AddLogHistoryTracking(item.Id, item.ObjectName);
                                        if (!item.Question.Contains(investigation.Question))
                                        {
                                            AddLogHistoryTrackingValue(item.Question, investigation.Question, "Question", historyTrackingId);
                                        }

                                        if (!item.Answer.Contains(investigation.Answer))
                                        {
                                            AddLogHistoryTrackingValue(item.Answer, investigation.Answer, "Answer", historyTrackingId);
                                        }
                                    }

                                    item.Question = investigation.Question;
                                    item.Answer = investigation.Answer;
                                    item.Order = investigation.Order;

                                    unitOfWork.UAUCInvestigationRepository.Update(item);
                                }
                            }

                        }

                        var rootCause = unitOfWork.UAUCRootCauseCategoryRepository.GetQuery()
                            .FirstOrDefault(x => x.UAUCReportId == entity.Id);

                        if (rootCause != null)
                        {
                            rootCause.RootCause = request.RootCauseCategory.RootCause;
                            rootCause.OthersRootCause = request.RootCauseCategory.OthersRootCause;

                            unitOfWork.UAUCRootCauseCategoryRepository.Update(rootCause);
                        }

                        break;

                    default:
                        break;

                }

                //core
                entity.UpdatedById = _signInManager.CurrentUserId;

                if (entity.ReporterId != null)
                {
                    entity.IsStaff = unitOfWork.UserRepository.GetQueryWithInactive(d => d.Id == entity.ReporterId)
                        .Any(d => d.CredentialSourceId != null);
                }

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
                    if (listParentChecklist.Any())
                        entity.ParentChecklistNames = $";{string.Join("; ", listParentChecklist)};";
                    else
                        entity.ParentChecklistNames = null;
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
                    if (listParentChecklist.Any())
                        entity.ParentChecklistNames = $";{string.Join("; ", listParentChecklist)};";
                    else
                        entity.ParentChecklistNames = null;
                }

                if (!string.IsNullOrEmpty(request.CompanyOid))
                {
                    var oracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();
                    entity.OracleCompanyName = oracleCompanyName;
                    entity.Department = oracleCompanyName;
                }
                else
                {
                    entity.OracleCompanyName = null;
                    entity.Department = null;
                }

                var uhseTenantId = unitOfWork.MDEnterpriseRepository.GetQuery(t => t.Id == entity.MDEnterpriseId)
                    .Select(t => t.UhseTenantId).FirstOrDefault();
                if (uhseTenantId != Guid.Empty)
                {
                    unitOfWork.UAUCReportRepository.Update(entity);
                }
                else
                {
                    unitOfWork.UAUCReportRepository.UpdateWithoutLog(entity);
                }
                unitOfWork.DataContext.Container = _componentContext;
                await unitOfWork.SaveChangesAsync();
                unitOfWork.DataContext.Container = null;

                #endregion

                // Update Hazard Classification
                entity.HazardClassification = string.Join("; ", request.HazardClassifications);

                //update checklist
                if (request.ChecklistIds != null && request.ChecklistIds.Any())
                {
                    await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, request.Id,
                        request.ChecklistIds);

                }

                if (request.CheckListWithRemarks?.Any() == true)
                {
                    await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckListWithRemark(unitOfWork, request.Id, request.CheckListWithRemarks);
                }

                //update activity
                if (request.ActivityIds != null && request.ActivityIds.Any())
                {
                    await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, request.Id,
                        request.ActivityIds);
                    var listActivityNames = unitOfWork.MDActivityRepository
                        .GetQuery(d => request.ActivityIds.Contains(d.Id)).Select(d => d.Name).ToList();
                    if (listActivityNames.Any())
                        entity.ActivityNames = $";{string.Join("; ", listActivityNames)};";
                }
                else
                {
                    entity.ActivityNames = null;
                }

                if (request.TypeOfEmergencyResponseId.HasValue && request.TypeOfEmergencyResponseId != Guid.Empty)
                {
                    entity.TypeOfEmergencyResponseId = request.TypeOfEmergencyResponseId;
                }

                if (request.CommandId != Guid.Empty && !string.IsNullOrEmpty(request.CompanyOid))
                {
                    var commandWorkflow = await unitOfWork.WorkflowStateCommandRepository.GetQueryById(request.CommandId)
                        .Select(d => new
                        {
                            d.InternalName,
                            d.DisplayName
                        })
                        .FirstOrDefaultAsync();
                    if (commandWorkflow != null)
                    {
                        switch (commandWorkflow.InternalName)
                        {
                            case "Submit":
                                var reporterEntity = await unitOfWork.UserRepository.GetByIdAsync(_signInManager.CurrentUserId);
                                if (reporterEntity != null)
                                {
                                    reporterEntity.CompanyOid = request.CompanyOid;
                                    reporterEntity.OracleCompanyName = await unitOfWork.OracleCompanyRepository.GetQuery(d => d.Oid == request.CompanyOid).Select(d => d.Name).FirstOrDefaultAsync();
                                }
                                break;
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

                if (entity.LocationId.HasValue && !entity.IsSafeAct && !entity.IsWFH)
                {
                    await Task.Run(() => NearRepeatHelper.UpdateNearRepeat(unitOfWork, entity.LocationId.Value, oldLocationId));
                }

                return true;
            }
            catch (Exception ex)
            {
                await _logRequestService.Log(request, ex);
                return false;
            }
        }

        private void AddLogHistoryTrackingValue(string oldValue, string newValue, string columnName, Guid historyTrackingId)
        {
            var historyTrackingValue = new HistoryTrackingValue
            {
                HistoryTrackingId = historyTrackingId,
                ColumnName = columnName,
                OldValue = oldValue,
                NewValue = newValue,
                Action = "Update",
                InsertedById = _signInManager.CurrentUserId,
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            unitOfWork.HistoryTrackingValueRepository.Add(historyTrackingValue);
        }

        private Guid AddLogHistoryTracking(Guid recordId, string objectName)
        {
            var historyTracking = new Petronas.Model.Entities.HistoryTracking
            {
                Id = Guid.NewGuid(),
                RecordId = recordId,
                RecordType = "Petronas.Model.Entities.UAUCInvestigation",
                ObjectName = objectName,
                InsertedById = _signInManager.CurrentUserId,
                SubObjectName = string.Empty,
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            unitOfWork.HistoryTrackingRepository.Add(historyTracking);
            return historyTracking.Id;
        }
    }
}
