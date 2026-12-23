using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowStateEmail;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowStateEmail
{
    public class DeleteWorkflowStateEmailHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowStateEmailViewModel>
    {
        public DeleteWorkflowStateEmailHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowStateEmailViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowStateEmailRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowStateEmailRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowStateEmailViewModel
            {
                Id = entity.Id
            };
        }
    }
}
