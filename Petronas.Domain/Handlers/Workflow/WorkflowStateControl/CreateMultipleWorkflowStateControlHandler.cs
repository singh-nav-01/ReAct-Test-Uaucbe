using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Workflow.WorkflowStateControl;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class CreateMultipleWorkflowControlHandler : BaseHandler, ICommandHandler<CreateMultipleWorkflowStateControlCommand, bool>
    {
        public CreateMultipleWorkflowControlHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<bool> ExecuteAsync(CreateMultipleWorkflowStateControlCommand request)
        {
            foreach (var item in request.ListWorkflowControlIds)
            {
                var wflStateControl = new Model.Entities.Workflow.WorkflowStateControl()
                {
                    WorkflowStateId = request.WorkflowStateId,
                    WorkflowControlId = item
                };
                unitOfWork.WorkflowStateControlRepository.Add(wflStateControl);
            }
            await unitOfWork.SaveChangesAsync();

            //return
            return true;
        }
    }
}
