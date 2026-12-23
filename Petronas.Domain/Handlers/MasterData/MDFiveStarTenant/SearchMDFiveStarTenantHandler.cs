using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFiveStarTenant
{
    public class SearchMDFiveStarTenantHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDFiveStarTenantViewModel>>
    {
        public SearchMDFiveStarTenantHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }
        public async Task<PaginatedResult<MDFiveStarTenantViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.MDFiveStarTenantRepository.GetQuery(true);

            if (!string.IsNullOrWhiteSpace(request.Name))
                q = q.Where(c => c.TenantName.Contains(request.Name));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            var totalCount = await q.CountAsync();

            var query = q.Select(x => new MDFiveStarTenantViewModel
            {
                Id = x.Id,
                TenantName = x.TenantName,
                IsActive = x.IsActive,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.TenantName);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<MDFiveStarTenantViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
