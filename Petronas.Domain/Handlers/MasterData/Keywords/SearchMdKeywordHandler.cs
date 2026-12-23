using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;


namespace Petronas.Domain.Handlers.MasterData.Keywords
{
    public class SearchMdKeywordHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<MDKeywordsViewModel>>
    {
        public SearchMdKeywordHandler(IPetronasUnitOfWork unitOfWork) :
              base(unitOfWork)
        {

        }

        public async Task<PaginatedResult<MDKeywordsViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.MDKeywordRepository.GetQuery(true);

            if (!string.IsNullOrWhiteSpace(request.Name))
                q = q.Where(c => c.Name.Contains(request.Name));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            var totalCount = await q.CountAsync();

            var query = q.Select(s => new MDKeywordsViewModel
            {
                Id = s.Id,
                IsActive = s.IsActive,
                UpdatedBy = s.UpdatedBy.DisplayName,
                UpdatedAt = s.UpdatedAt,
                Name = s.Name,
                Type = s.Type,
                ListKeywordMapping = s.MDKeywordMappings
                                    .Select(x => new MDKeywordMappingViewModel
                                    {
                                        Id = x.Id,
                                        Name = x.Name,
                                        IsActive = x.IsActive,
                                        UpdatedBy = x.UpdatedBy.DisplayName,
                                        UpdatedAt = x.UpdatedAt,
                                    }).ToList()
            });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(request.PageNumber * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<MDKeywordsViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
