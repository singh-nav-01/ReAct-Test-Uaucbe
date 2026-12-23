using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC.UaucReportOtherObserver
{
    public class DeleteUaucOtherObserverReportHandler : BaseHandler, ICommandHandler<DeleteOtherObserverCommand, bool>
    {
        public DeleteUaucOtherObserverReportHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
           PetronasUserManager userManager,
           IUserIdentity userIdentity) :
           base(unitOfWork, userManager, userIdentity)
        {
        }
        public bool Execute(DeleteOtherObserverCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteOtherObserverCommand request)
        {
            var entity = await unitOfWork.UAUCReportOtherObserverRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);
            if (!entity) return false; //no entity found

            unitOfWork.UAUCReportOtherObserverRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }

    }
}
