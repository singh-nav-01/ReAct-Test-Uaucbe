using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.Workflow.WorkflowActor;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Workflow.WorkflowActor
{
    public class DeleteWorkflowActorHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, WorkflowActorViewModel>
    {
        public DeleteWorkflowActorHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<WorkflowActorViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.WorkflowActorRepository.GetByIdAsync(request.Id);
            if (entity == null) return null; //no entity found

            unitOfWork.WorkflowActorRepository.Delete(entity);

            //delete WorkflowStateTaskAuthorize
            unitOfWork.WorkflowStateTaskAuthorizeRepository.Delete(c => c.WorkflowActorId == request.Id);

            //delete WorkflowStateEmailAuthorize
            unitOfWork.WorkflowStateEmailAuthorizeRepository.Delete(c => c.WorkflowActorId == request.Id);

            //delete WorkflowStateControlAuthorize
            unitOfWork.WorkflowStateControlAuthorizeRepository.Delete(c => c.WorkflowActorId == request.Id);

            //delete WorkflowStateCommandAuthorize
            unitOfWork.WorkflowStateCommandAuthorizeRepository.Delete(c => c.WorkflowActorId == request.Id);

            await unitOfWork.SaveChangesAsync();

            return new WorkflowActorViewModel
            {
                Id = entity.Id
            };
        }
    }
}
