using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateControl;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateControl
{
    public class DeleteWorkflowStateControlHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowStateControlViewModel>
    {
        public DeleteWorkflowStateControlHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowStateControlViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowStateControlRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowStateControlRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateControlViewModel
            {
                Id = entity.Id
            };
        }
    }
}
