using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowState;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowState
{
    public class DeleteWorkflowStateHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowStateViewModel>
    {
        public DeleteWorkflowStateHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowStateViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowStateRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowStateRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateViewModel
            {
                Id = entity.Id
            };
        }
    }
}
