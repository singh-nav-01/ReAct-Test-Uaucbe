using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using Petronas.Domain.ViewModel.UAUC;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetWorkflowInformationHandler : BaseHandler, ICommandHandler<GetWorkflowInformationCommand, UaucReportViewModel>
    {
        private readonly IComponentContext _componentContext;

        public GetWorkflowInformationHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
        }

        public async Task<UaucReportViewModel> ExecuteAsync(GetWorkflowInformationCommand request)
        {
            var result = await unitOfWork.UAUCReportRepository.GetQueryById(request.Id)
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
                    //SponsoringDepartmentId = m.SponsoringDepartmentId,
                    CompanyOid = m.CompanyOid,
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
                    SubDepartmentId = m.SubDepartmentId
                })
                .FirstOrDefaultAsync();

            if (result == null)
            {
                return new UaucReportViewModel();
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.UAUCReport,
                new Petronas.Workflow.Model.WorkflowParamBase()
                {
                    RecordId = request.Id,
                    UpdatingData = result
                });

            return result;
        }
    }
}
