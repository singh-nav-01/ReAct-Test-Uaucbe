using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Workflow.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetUaucReportHandler : BaseHandler, ICommandHandler<GetByIdCommand, UaucReportViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        private readonly List<string> LstField = new List<string>()
        {
            "Company","Department"
        };

        public GetUaucReportHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public async Task<UaucReportViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var recordId = request.Id;

            var enterpriseSelectedId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            var result = await unitOfWork.UAUCReportRepository.GetQueryById(recordId)
                .Select(m => new UaucReportViewModel
                {
                    Id = m.Id,
                    RunningNumber = m.RunningNumber,
                    ReportNo = m.ReportNo,
                    IsSubmitOwnReport = m.IsSubmitOwnReport,
                    TypeOfSubmission = m.TypeOfSubmission,
                    IsRegisteredUser = m.IsRegisteredUser,
                    Department = m.Department,
                    Reporter = m.Reporter,
                    ReporterId = m.ReporterId,
                    ObservationDateTime = m.ObservationDateTime,
                    LocationId = m.LocationId,
                    LocationPdtId = m.LocationPdtId,
                    ExactLocation = m.ExactLocation,
                    Observation = m.Observation,
                    HazardDescription = m.HazardDescription,
                    IsUnsafeAct = m.IsUnsafeAct,
                    IsUnsafeCondition = m.IsUnsafeCondition,
                    IsWFH = m.IsWFH,
                    IsNearMiss = m.IsNearMiss,
                    CorrectionImmediateAction = m.CorrectionImmediateAction,
                    CorrectionImmediateActionStatusId = m.CorrectionImmediateActionStatusId,
                    OtherChecklists = m.OtherChecklists,
                    EndorserUserName = m.EndorserUserName,
                    EndorserUserId = m.EndorserUserId,
                    ResumptionAuthorityId = m.ResumptionAuthorityId,
                    WorkflowInstanceId = m.WorkflowInstanceId,
                    //Status = m.Status,
                    HasSubmittedAllFindings = m.HasSubmittedAllFindings,
                    IsProcessSafety = m.IsProcessSafety,
                    IsSafeAct = m.IsSafeAct,
                    StopWork = m.StopWork,
                    PtwRelated = m.PtwRelated,
                    PtwNumber = m.PtwNumber,
                    InsertedAt = m.InsertedAt,
                    ActionTaken = m.ActionTaken,
                    CompanyOid = m.CompanyOid,
                    SponsoringDepartmentId = m.SponsoringDepartmentId,
                    InsertedById = m.InsertedById,
                    MdSWACategoryId = m.MDSWACategoryId,
                    MDEnterpriseId = m.MDEnterpriseId,
                    LevelId = m.LevelId,
                    OrganizationId = m.CompanyId,
                    IsSyncFromUhse = m.IsSyncFromUhse,
                    IsFromMobile = m.IsFromMobile,
                    TenantCareUserId = m.TenantCareUserId,
                    IsHse = m.IsHse,
                    IsOfflineMode = m.IsOfflineMode,
                    NumberOfPeopleObserved = m.NumberOfPeopleObserved,
                    ActivityPerformedBy = m.ActivityPerformedBy,
                    RemarkOtherActivity = m.Remark,
                    CompanyActivityPerformed = m.Company,
                    IsProcessArea = m.IsProcessArea,
                    ClosureRemark = m.ClosureRemark,
                    SubDepartmentId = m.SubDepartmentId,
                    AiscObservationSource = m.AiscObservationSource,
                    HazardClassification = m.HazardClassification,
                    IsHighPotential = m.IsHighPotential,
                    InvestigationRootCause = m.InvestigationRootCause,
                    TypeOfEmergencyResponseId = m.TypeOfEmergencyResponseId,
                    AiscAttachment = m.AiscAttachment,
                    LocationImId = m.LocationImId,
                    IncidentId = m.IncidentId,
                    IncidentNo = m.IncidentNo,
                    IsResolveMySelf = m.IsResolveMySelf,
                    EndorserResumptionDepartmentId = m.EndorserResumptionDepartmentId,
                    IsGeneratedByPublicForm = m.IsGeneratedByPublicForm
                })
                .FirstOrDefaultAsync();

            if (result == null)
            {
                result = new UaucReportViewModel()
                {
                    Id = recordId,
                    ReportNo = Constant.System.SystemGeneratedOnSave,
                    Status = Constant.System.SystemGeneratedOnSave,
                    IsSubmitOwnReport = true,
                    IsRegisteredUser = true,
                    Reporter = _signInManager.CurrentUser.DisplayName,
                    ReporterUserName = _signInManager.CurrentUserName,
                    ReporterId = _signInManager.CurrentUserId,
                    MDEnterpriseId = _signInManager.ListSelectedOpuIds[0],
                    IsSyncFromUhse = false,
                    IsFromMobile = false,
                    IsOfflineMode = false,
                    IsActiveLocation = true,
                };

                var lastReportByUser = await unitOfWork.UAUCReportRepository
                    .GetQuery(t => t.MDEnterpriseId == result.MDEnterpriseId && t.InsertedById == result.ReporterId)
                    .OrderByDescending(t => t.InsertedAt).FirstOrDefaultAsync();

                if (lastReportByUser != null)
                {
                    result.LocationId = lastReportByUser.LocationId;
                    result.SubDepartmentId = lastReportByUser.SubDepartmentId;
                }

                var user = unitOfWork.UserRepository.GetById(_signInManager.CurrentUserId);
                if (user != null)
                {
                    var departmentName = unitOfWork.UserDepartmentMappingRepository.GetQuery().Where(x => x.EnterpriseId == result.MDEnterpriseId && x.UserId == user.Id && x.DepartmentId.HasValue)
                                            .Join(unitOfWork.MDLocationRepository.GetQuery(), map => map.DepartmentId, loc => loc.Id, (map, loc) => loc.Name)
                                            .FirstOrDefault();
                    result.Department = departmentName;
                }
            }

            if (string.IsNullOrEmpty(result.Reporter) &&
                result.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport)
            {
                var insertedBy = unitOfWork.UserRepository.GetQuery().FirstOrDefault(c => c.Id == result.InsertedById);

                result.Reporter = insertedBy != null
                    ? insertedBy.DisplayName != null ? insertedBy.DisplayName : insertedBy.UserName
                    : string.Empty;

            }

            var hazardClassifications = new List<string>();
            if (result.IsUnsafeAct)
            {
                hazardClassifications.Add(Constant.UAUC.HazardClassification.UnsafeAct);
            }

            if (result.IsUnsafeCondition)
            {
                hazardClassifications.Add(Constant.UAUC.HazardClassification.UnsafeCondition);
            }

            if (result.IsSafeAct)
            {
                hazardClassifications = new List<string>();
                hazardClassifications.Add(Constant.UAUC.HazardClassification.SafeObservation);
                hazardClassifications.Add(Constant.UAUC.HazardClassification.SafeAct);
            }

            if (result.IsWFH)
            {
                hazardClassifications.Add(Constant.UAUC.HazardClassification.WorkFromHome);
            }

            if (result.IsNearMiss ||
                (result.HazardClassification != null &&
                    result.HazardClassification.Contains(Constant.UAUC.HazardClassification.NearMiss)))
            {
                hazardClassifications.Add(result.HazardClassification);

                var investigationDetail = unitOfWork.UAUCInvestigationRepository.GetQuery()
                                .Where(x => x.UAUCReportId == result.Id)
                                .Select(x => new InvestigationDetailModel
                                {
                                    Id = x.Id,
                                    Question = x.Question,
                                    Answer = x.Answer,
                                    Order = x.Order,
                                })
                                .OrderBy(x => x.Order)
                                .ToList();

                var lstRecordId = investigationDetail.Select(x => x.Id).ToList();
                lstRecordId.Add(result.Id);

                var historyTrackingInvestigation = unitOfWork.HistoryTrackingValueRepository
                                             .GetQuery(x => x.HistoryTracking != null
                                                && lstRecordId.Contains(x.HistoryTracking.RecordId)
                                                && (x.HistoryTracking.RecordType == Constant.RecordType.Investigation
                                                    || x.ColumnName == "Investigation Details Root Cause"))
                                             .Select(x => new
                                             {
                                                 x.UpdatedAt,
                                                 RecordId = x.HistoryTracking.RecordId,
                                                 x.HistoryTracking.RecordType,
                                                 x.ColumnName,
                                             })
                                             .ToList();

                result.TimeUpdateInvestigationRootCause = historyTrackingInvestigation
                                                        .OrderByDescending(x => x.UpdatedAt)
                                                        .FirstOrDefault(x => x.RecordId == result.Id)?.UpdatedAt.ConvertToLocalTime().ToString("MM/dd/yyyy hh:mm tt");

                result.InvestigationDetail = investigationDetail.Select(x =>
                                            {
                                                var timeUpdated = historyTrackingInvestigation
                                                                 .OrderByDescending(h => h.UpdatedAt)
                                                                 .FirstOrDefault(h => h.RecordId == x.Id)?.UpdatedAt;
                                                return new InvestigationDetailModel
                                                {
                                                    Id = x.Id,
                                                    Question = x.Question,
                                                    Answer = x.Answer,
                                                    Order = x.Order,
                                                    TimeUpdated = timeUpdated.HasValue ? timeUpdated.Value.ConvertToLocalTime().ToString("MM/dd/yyyy hh:mm tt") : null
                                                };
                                            })
                                             .ToList();

                var rootcause = unitOfWork.UAUCRootCauseCategoryRepository.GetQuery()
                                .Where(x => x.UAUCReportId == result.Id)
                                .Select(x => new RootCauseCategoryModel
                                {
                                    RootCause = x.RootCause,
                                    OthersRootCause = x.OthersRootCause,
                                })
                                .FirstOrDefault();

                result.RootCauseCategory = rootcause;
            }

            result.HazardClassifications = hazardClassifications;

            var locationIds = new List<Guid>();
            if (result.LocationId.HasValue)
            {
                locationIds.Add(result.LocationId.Value);

                var location = unitOfWork.MDLocationRepository
                    .GetQuery(true).FirstOrDefault(c => c.Id == result.LocationId.Value);
                if (location != null)
                {
                    result.LocationName = location.Name;
                    result.IsActiveLocation = location.IsActive;
                }
            }

            if (result.LocationPdtId.HasValue)
            {
                result.LocationPdtIds = new List<Guid>() { result.LocationPdtId.Value };
            }

            if (result.LocationImId.HasValue)
            {
                result.LocationImIds = new List<Guid>() { result.LocationImId.Value };
            }

            if (result.ObservationDateTime.HasValue)
            {
                string observationTime = result.ObservationDateTime.Value.ToString("hh:mm tt");
                result.ObservationOnlyTime = observationTime;
            }

            var uaucReportActivity = unitOfWork.UAUCReportActivityRepository.GetQuery()
                .Where(u => u.UAUCReportId == recordId);

            result.UAUCReportActivityIds = uaucReportActivity.Select(u => u.ActivityId).ToList();

            result.LocationIds = locationIds;
            if (result.IncidentId.HasValue)
            {
                result.IncidentUrl =
                    ($"{CommonHelper.GetAppSetting(Constant.Configuration.IMRootUrl)}/web/im/incident/{result.IncidentId.Value}");
            }

            GetCompulsorySetting(enterpriseSelectedId, result);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.UAUCReport,
                new Petronas.Workflow.Model.WorkflowParamBase()
                {
                    RecordId = recordId,
                    UpdatingData = result
                });

            return result;
        }

        private void GetCompulsorySetting(Guid enterpriseSelectedId, UaucReportViewModel result)
        {
            var lstEnterpriseTemp = new List<Guid>()
            {
                enterpriseSelectedId
            };

            var lstEnterpriseParentId = EnterpriseHelper.GetListEnterpriseParentId(enterpriseSelectedId, lstEnterpriseTemp);
            if (lstEnterpriseParentId.Any())
                lstEnterpriseTemp.AddRange(lstEnterpriseParentId);
            else
            {
                var lstEnterpriseChildId = EnterpriseHelper.GetListEnterpriseIdByEnterpriseIdParent(unitOfWork, enterpriseSelectedId);
                if (lstEnterpriseChildId.Any())
                    lstEnterpriseTemp.AddRange(lstEnterpriseChildId);
            }

            var compulsorySettingInDB = unitOfWork.MDCompulsorySettingRepository
                                                        .GetQuery(true)
                                                        .Where(x => x.EnterpriseId.HasValue && lstEnterpriseTemp.Contains(x.EnterpriseId.Value))
                                                        .ToList();

            var compulsorySettingTemp = new List<UaucCompulsorySetting>();

            if (compulsorySettingInDB.Any())
            {
                foreach (var field in LstField)
                {
                    foreach (var parentId in lstEnterpriseTemp)
                    {
                        var compulsorySettingByEnterpriseId = compulsorySettingInDB.FirstOrDefault(x => x.Name == field && x.EnterpriseId == parentId);
                        if (compulsorySettingByEnterpriseId != null)
                        {
                            compulsorySettingTemp.Add(new UaucCompulsorySetting
                            {
                                Id = compulsorySettingByEnterpriseId.Id,
                                Name = compulsorySettingByEnterpriseId.Name,
                                Type = compulsorySettingByEnterpriseId.Type,
                                IsCompulsory = compulsorySettingByEnterpriseId.IsCompulsory
                            });
                            break;
                        }
                    }
                }

                result.CompulsorySettings = compulsorySettingTemp;
            }
        }

    }
}
