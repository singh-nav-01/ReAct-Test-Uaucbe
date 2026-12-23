using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarTenant
{
    public class GetMDFiveStarTenantByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDFiveStarTenantViewModel>
    {
        public GetMDFiveStarTenantByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<MDFiveStarTenantViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var mdFiveStarTenant = await unitOfWork.MDFiveStarTenantRepository
                                   .GetQuery(true)
                                   .Where(x => x.Id == request.Id)
                                   .Select(x => new MDFiveStarTenantViewModel
                                   {
                                       Id = x.Id,
                                       TenantName = x.TenantName,
                                       IsActive = x.IsActive,
                                   })
                                   .FirstOrDefaultAsync();

            return mdFiveStarTenant ?? new MDFiveStarTenantViewModel();
        }
    }
}
