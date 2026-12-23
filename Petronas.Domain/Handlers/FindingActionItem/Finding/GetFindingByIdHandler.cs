using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.FindingActionItem;
using Petronas.Workflow.Base;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class GetFindingByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, FindingViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly IComponentContext _componentContext;

        public GetFindingByIdHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IComponentContext componentContext,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
            _componentContext = componentContext;
            _signInManager = signInManager;
        }

        public FindingViewModel Execute(GetByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<FindingViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var recordId = request.Id;
            var result = await unitOfWork.FindingRepository.GetQuery(x => x.Id == request.Id).Select(m => new FindingViewModel
            {
                Id = m.Id,
                RunningNumber = m.RunningNumber,
                FindingCategoryId = m.FindingCategoryId,
                WorkflowInstanceId = m.WorkflowInstanceId,
                //Status = m.Status,
                FindingDetails = m.FindingDetails,
                InsertedAt = m.InsertedAt,
                UAUCReportId = m.UAUCReportId,
                MDEnterpriseId = m.MDEnterpriseId,
            })
                .FirstOrDefaultAsync();
            var uaucReport = await unitOfWork.UAUCReportRepository.GetQuery()
                .Where(a => a.Id == result.UAUCReportId)
                .Select(a => new { a.ReportNo, a.EndorserUserId }).FirstOrDefaultAsync();
            result.UAUCReportNo = uaucReport.ReportNo;
            result.EndorserId = uaucReport.EndorserUserId;
            var totalActionItem = await unitOfWork.ActionItemRepository.GetQuery(x => x.FindingId == request.Id)
                .CountAsync();
            if (result != null)
            {
                result.TotalActionItem = totalActionItem;
                var wfBase = new WorkflowConfigurationBase(_componentContext);
                result.Workflow = await wfBase.GetWorkflowInformation(
                    WorkflowConfigurationConstant.WorkflowName.UAUCFinding,
                    new Petronas.Workflow.Model.WorkflowParamBase()
                    {
                        RecordId = recordId,
                        UpdatingData = result
                    });
            }

            return result;
        }
    }
}
