using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarTenant
{
    public class DeleteMDFiveStarTenantByIdHandler : BaseHandler, ICommandHandler<DeleteMDFiveStarTenantByIdCommand, bool>
    {
        public DeleteMDFiveStarTenantByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteMDFiveStarTenantByIdCommand request)
        {
            var mdFiveStarTenant = await unitOfWork.MDFiveStarTenantRepository.GetByIdAsync(request.Id);

            if (mdFiveStarTenant == null)
                return false;

            unitOfWork.MDFiveStarTenantRepository.Delete(mdFiveStarTenant);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
