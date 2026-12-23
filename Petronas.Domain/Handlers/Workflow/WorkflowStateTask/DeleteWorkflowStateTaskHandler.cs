using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateTask;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateTask
{
    public class DeleteWorkflowStateTaskHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowStateTaskViewModel>
    {
        public DeleteWorkflowStateTaskHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowStateTaskViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowStateTaskRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowStateTaskRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateTaskViewModel
            {
                Id = entity.Id
            };
        }
    }
}
