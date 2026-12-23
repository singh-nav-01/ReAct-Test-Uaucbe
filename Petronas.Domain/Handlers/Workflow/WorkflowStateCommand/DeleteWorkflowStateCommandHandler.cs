using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateCommand;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateCommand
{
    public class DeleteWorkflowStateCommandHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowStateCommandViewModel>
    {
        public DeleteWorkflowStateCommandHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowStateCommandViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowStateCommandRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowStateCommandRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateCommandViewModel
            {
                Id = entity.Id
            };
        }
    }
}
