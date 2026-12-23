using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDAccessRight
{
    public class SearchMDAccessRightHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDAccessRightViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMDAccessRightHandler(IPetronasUnitOfWork unitOfWork,
            IApplicationSignInManager signInManager) :
                base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MDAccessRightViewModel>> ExecuteAsync(
            SearchCommand request)
        {
            var pageIndex = request.PageNumber;
            var q = unitOfWork.MDAccessRightRepository.GetQuery(true);

            //  Search
            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.Name.Contains(request.Keyword));

            var totalCount = await q.CountAsync();

            var query = q.Select(e => new MDAccessRightViewModel
            {
                Id = e.Id,
                Name = e.Name,
                Sequence = e.Sequence,
                Category = e.Category,
                Description = e.Description,
                UpdatedAt = e.UpdatedAt,
                UpdatedBy = e.UpdatedBy.DisplayName,
                IsActive = e.IsActive,
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var result = await query.Skip(pageIndex * request.PageSize)
                .Take(request.PageSize).ToListAsync();

            return new PaginatedResult<MDAccessRightViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}