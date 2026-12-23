using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDSWACategory
{
    public class SearchMdSwaCategoryHandler : BaseHandler,
        ICommandHandler<SearchCommand, PaginatedResult<MdswaCategoryViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;
        public SearchMdSwaCategoryHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public PaginatedResult<MdswaCategoryViewModel> Execute(SearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<MdswaCategoryViewModel>> ExecuteAsync(SearchCommand request)
        {
            var q = unitOfWork.MDSWACategoryRepository.GetQuery(true);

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
                .Select(m => new MdswaCategoryViewModel()
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    IsActive = m.IsActive,
                    Type = m.Type,
                    ColorCode = m.ColorCode,
                    UpdatedAt = m.UpdatedAt,
                    InsertedAt = m.InsertedAt
                });

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                query = query.OrderBy(o => o.Name);
            }
            else
            {
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            IQueryable<MdswaCategoryViewModel> swaCategories = query;
            if (request.PageSize != 0)
            {
                swaCategories = query.Skip(request.PageNumber * request.PageSize).Take(request.PageSize);
            }

            return new PaginatedResult<MdswaCategoryViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                swaCategories.ToList());
        }
    }
}