using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUC;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class DeleteUAUCReportOtherResumptionAuthorityHandler : BaseHandler, ICommandHandler<DeleteUAUCReportOtherResumptionAuthorityByIdCommand, bool>
    {
        public DeleteUAUCReportOtherResumptionAuthorityHandler(IPetronasHistoryTrackingUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public bool Execute(DeleteUAUCReportOtherResumptionAuthorityByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<bool> ExecuteAsync(DeleteUAUCReportOtherResumptionAuthorityByIdCommand request)
        {
            var entity = await unitOfWork.UAUCReportOtherResumptionAuthorityRepository
                .GetQuery()
                .AnyAsync(c => c.Id == request.Id);
            if (!entity) return false; //no entity found

            unitOfWork.UAUCReportOtherResumptionAuthorityRepository.Delete(c => c.Id == request.Id);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
