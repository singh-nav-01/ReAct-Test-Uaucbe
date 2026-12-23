using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class DeleteActionItemOtherActionVerifierHandler : BaseHandler, ICommandHandler<DeleteActionItemActionVerifierCommand, bool>
    {
        public DeleteActionItemOtherActionVerifierHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(DeleteActionItemActionVerifierCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteActionItemActionVerifierCommand request)
        {
            var entity = await unitOfWork.ActionVerifierRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);
            if (!entity) return false; //no entity found

            unitOfWork.ActionVerifierRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
