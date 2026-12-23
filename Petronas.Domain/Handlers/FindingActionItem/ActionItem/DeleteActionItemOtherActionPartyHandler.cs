using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.FindingActionItem;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.FindingActionItem
{
    public class DeleteActionItemOtherActionPartyHandler : BaseHandler, ICommandHandler<DeleteActionItemOtherActionPartyCommand, bool>
    {
        public DeleteActionItemOtherActionPartyHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(DeleteActionItemOtherActionPartyCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteActionItemOtherActionPartyCommand request)
        {
            var entity = await unitOfWork.ActionItemOtherActionPartyRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);
            if (!entity) return false; //no entity found

            unitOfWork.ActionItemOtherActionPartyRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
