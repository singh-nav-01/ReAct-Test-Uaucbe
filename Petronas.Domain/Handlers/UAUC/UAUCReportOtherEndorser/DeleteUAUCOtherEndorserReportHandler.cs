using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class DeleteUaucOtherEndorserReportHandler : BaseHandler, ICommandHandler<DeleteUAUCOtherEndorserReportByIdCommand, bool>
    {
        public DeleteUaucOtherEndorserReportHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(DeleteUAUCOtherEndorserReportByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteUAUCOtherEndorserReportByIdCommand request)
        {
            var entity = await unitOfWork.UAUCReportOtherEndorserRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);
            if (!entity) return false; //no entity found

            unitOfWork.UAUCReportOtherEndorserRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
