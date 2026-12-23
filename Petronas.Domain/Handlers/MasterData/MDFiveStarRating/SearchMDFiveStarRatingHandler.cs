using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarRating
{
    public class SearchMDFiveStarRatingHandler : BaseHandler, ICommandHandler<SearchMDFiveStarRatingCommand, PaginatedResult<MDFiveStarRatingViewModel>>
    {
        public SearchMDFiveStarRatingHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<PaginatedResult<MDFiveStarRatingViewModel>> ExecuteAsync(SearchMDFiveStarRatingCommand request)
        {
            var q = unitOfWork.MDFiveStarRatingRepository.GetQuery(true);

            if (!string.IsNullOrWhiteSpace(request.Name))
                q = q.Where(c => c.Name.Contains(request.Name));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            if (request.TenantId.HasValue)
                q = q.Where(c => c.MDFiveStarTenantId == request.TenantId.Value);

            if (request.StartDate.HasValue)
            {
                var fromDate = request.StartDate.Value.Date;
                q = q.Where(d => d.StartDate >= fromDate);
            }
            if (request.EndDate.HasValue)
            {
                var toDate = request.EndDate.Value.Date.AddDays(1).AddSeconds(-1);
                q = q.Where(d => d.EndDate <= toDate);
            }

            var totalCount = await q.CountAsync();

            var query = q.Select(x => new MDFiveStarRatingViewModel
            {
                Id = x.Id,
                Name = x.Name,
                StartDate = x.StartDate,
                EndDate = x.EndDate,
                IsActive = x.IsActive,
                ReferenceNumber = x.ReferenceNumber,
                TenantId = x.MDFiveStarTenantId,
                TenantName= x.MDFiveStarTenant.TenantName,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<MDFiveStarRatingViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
