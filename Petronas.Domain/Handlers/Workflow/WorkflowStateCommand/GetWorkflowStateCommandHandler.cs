using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateCommand
{
    public class GetWorkflowStateCommandHandler : BaseHandler, ICommandHandler<GetByIdCommand, WorkflowStateCommandViewModel>
    {
        public GetWorkflowStateCommandHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<WorkflowStateCommandViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.WorkflowStateCommandRepository.GetQuery()
                .Where(i => i.Id == request.Id)
                .Select(m => new WorkflowStateCommandViewModel
                {
                    Id = m.Id,
                    InternalName = m.InternalName,
                    DisplayName = m.DisplayName,
                    Description = m.Description,
                    VisibilityCustomScriptFunction = m.VisibilityCustomScriptFunction,
                    Order = m.Order,
                    NextStateId = m.NextStateId,
                    ActionCustomScriptFunction = m.ActionCustomScriptFunction,
                    WorkflowTaskAction = m.WorkflowTaskAction,
                    CustomImplementation = m.CustomImplementation,
                    WorkflowStateId = m.WorkflowStateId,
                    IsAllowPermissionChecking = m.IsAllowPermissionChecking,
                    WorkflowActorIds = m.WorkflowStateCommandAuthorizes.Select(c => c.WorkflowActorId)
                })
                .FirstOrDefaultAsync();
            return result;
        }
    }
}
