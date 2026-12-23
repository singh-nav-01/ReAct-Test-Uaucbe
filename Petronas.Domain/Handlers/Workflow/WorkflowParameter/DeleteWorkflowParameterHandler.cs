using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowParameter;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowParameter
{
    public class DeleteWorkflowParameterHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowParameterViewModel>
    {
        public DeleteWorkflowParameterHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowParameterViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowParameterRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowParameterRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return new WorkflowParameterViewModel
            {
                Id = entity.Id
            };
        }
    }
}
