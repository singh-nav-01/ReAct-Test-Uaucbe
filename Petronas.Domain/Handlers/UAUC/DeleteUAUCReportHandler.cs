using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class DeleteUaucReportHandler : BaseHandler, ICommandHandler<UAUCReportDeleteByIdCommand, bool>
    {
        public DeleteUaucReportHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(UAUCReportDeleteByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(UAUCReportDeleteByIdCommand request)
        {
            var entity = await unitOfWork.UAUCReportRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);

            if (!entity) return false; //no entity found

            unitOfWork.UAUCReportRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
