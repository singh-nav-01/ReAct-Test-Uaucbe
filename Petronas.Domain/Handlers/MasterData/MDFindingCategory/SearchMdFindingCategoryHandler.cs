using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDFindingCategory
{
    public class SearchMdFindingCategoryHandler : BaseHandler,
        ICommandHandler<SearchCommand, PaginatedResult<MDFindingCategoryViewModel>>
    {
        public SearchMdFindingCategoryHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public PaginatedResult<MDFindingCategoryViewModel> Execute(SearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<MDFindingCategoryViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.MDFindingCategoryRepository.GetQuery(request.IncludeInactive);

            //filter data
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                q = q.Where(c => c.Name.Contains(request.Keyword));
            }

            if (request.IsActive.HasValue)
            {
                q = q.Where(c => c.IsActive == request.IsActive.Value);
            }

            if (request.Name != null)
            {
                q = q.Where(c => c.Name.Contains(request.Name));
            }


            //get result
            var totalCount = await q.CountAsync();

            var query = q
                .Select(m => new MDFindingCategoryViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    IsActive = m.IsActive,
                    Sequence = m.Sequence,
                    UpdatedAt = m.UpdatedAt,
                    InsertedAt = m.InsertedAt
                    //IsActive = s.IsActive
                });

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderBy(o => o.Name);
            }
            else
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }


            IQueryable<MDFindingCategoryViewModel> findingCategories = query;
            if (request.PageSize != 0)
            {
                findingCategories = query.Skip(request.PageNumber * request.PageSize).Take(request.PageSize);
            }


            return new PaginatedResult<MDFindingCategoryViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                findingCategories.ToList());

        }
    }
}