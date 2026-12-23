using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class GetWorkflowStateHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowStateViewModel>
    {
        public GetWorkflowStateHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowStateViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowStateRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowStateViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Order = m.Order,
                    IsBegin = m.IsBegin,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowConfigurationId = m.WorkflowConfigurationId,
                    DefaultMode = m.DefaultMode
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
