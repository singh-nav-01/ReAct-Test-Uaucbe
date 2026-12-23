using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowControl;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowControl
{
    public class DeleteWorkflowControlHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowControlViewModel>
    {
        public DeleteWorkflowControlHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowControlViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowControlRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowControlRepository.Delete(entity);

            //delete WorkflowStateControl
            var workflowStateControlIds = unitOfWork.WorkflowStateControlRepository.GetQuery().Where(c => c.WorkflowControlId == request.Id).Select(c => c.Id);
            unitOfWork.WorkflowStateControlRepository.Delete(c => workflowStateControlIds.Contains(c.Id));

            //delete WorkflowStateControlAuthorize
            unitOfWork.WorkflowStateControlAuthorizeRepository.Delete(c => workflowStateControlIds.Contains(c.WorkflowStateControlId));



            await unitOfWork.SaveChangesAsync();

            return new WorkflowControlViewModel
            {
                Id = entity.Id
            };
        }
    }
}
