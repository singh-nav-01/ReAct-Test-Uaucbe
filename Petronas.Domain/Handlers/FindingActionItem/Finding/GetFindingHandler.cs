using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class GetFindingHandler : BaseHandler, ICommandHandler<FindingSearchCommand, FindingViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public GetFindingHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public FindingViewModel Execute(FindingSearchCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<FindingViewModel> ExecuteAsync(FindingSearchCommand request)
        {
            var recordId = request.Id;

            var result = await unitOfWork.FindingRepository.GetQuery(x => x.UAUCReportId == request.UAUCReportId && x.Id == request.Id)
                             .Select(m => new FindingViewModel
                             {
                                 Id = m.Id,
                                 RunningNumber = m.RunningNumber,
                                 FindingCategoryId = m.FindingCategoryId,
                                 WorkflowInstanceId = m.WorkflowInstanceId,
                                 //Status = m.Status,
                                 FindingDetails = m.FindingDetails,
                                 InsertedAt = m.InsertedAt,
                                 MDEnterpriseId = m.MDEnterpriseId,
                             })
                             .FirstOrDefaultAsync() ?? new FindingViewModel()
                             {
                                 Id = recordId,
                                 Status = Constant.System.SystemGeneratedOnSave,
                             };
            var uaucReport = await unitOfWork.UAUCReportRepository.GetQuery().Where(a => a.Id == request.UAUCReportId)
                .Select(a => new { a.ReportNo, a.EndorserUserId, a.Id, a.Observation }).FirstOrDefaultAsync();
            result.UAUCReportNo = uaucReport.ReportNo;
            result.EndorserId = uaucReport.EndorserUserId;
            result.UAUCReportId = uaucReport.Id;
            result.FindingDetails = uaucReport.Observation;
            var totalActionItem = await unitOfWork.ActionItemRepository.GetQuery(x => x.FindingId == request.Id)
                .CountAsync();
            result.TotalActionItem = totalActionItem;
            var wfBase = new WorkflowConfigurationBase(_componentContext);
            result.Workflow = await wfBase.GetWorkflowInformation(
                WorkflowConfigurationConstant.WorkflowName.UAUCFinding,
                new Petronas.Workflow.Model.WorkflowParamBase()
                {
                    RecordId = recordId,
                    UpdatingData = result
                });

            return result;
        }
    }
}
