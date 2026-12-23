using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarRating
{
    public class GetMdFiveStarRatingByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDFiveStarRatingViewModel>
    {
        public GetMdFiveStarRatingByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<MDFiveStarRatingViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var mdFiveRating = await unitOfWork.MDFiveStarRatingRepository
                                   .GetQuery(true)
                                   .Where(x => x.Id == request.Id)
                                   .Select(x => new MDFiveStarRatingViewModel
                                   {
                                       Id = x.Id,
                                       Name = x.Name,
                                       StartDate = x.StartDate,
                                       EndDate = x.EndDate,
                                       IsActive = x.IsActive,
                                       ReferenceNumber = x.ReferenceNumber,
                                       TenantId = x.MDFiveStarTenantId,
                                       TenantName = x.MDFiveStarTenant.TenantName,
                                   })
                                   .FirstOrDefaultAsync();

            return mdFiveRating == null ? new MDFiveStarRatingViewModel() : mdFiveRating;
        }
    }
}
