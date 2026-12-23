using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowConfiguration;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowConfiguration
{
    public class DeleteWorkflowConfigurationHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowConfigurationViewModel>
    {
        public DeleteWorkflowConfigurationHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowConfigurationViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowConfigurationRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowConfigurationRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowConfigurationViewModel
            {
                Id = entity.Id
            };
        }
    }
}
