using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.RootCause
{
    public class SearchRootCauseHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<RootCauseModel>>
    {
        public SearchRootCauseHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }
        public PaginatedResult<RootCauseModel> Execute(SearchCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PaginatedResult<RootCauseModel>> ExecuteAsync(SearchCommand request)
        {
            var pageIndex = request.PageNumber;
            var query = unitOfWork.RootCauseRepository.GetQuery(request.IncludeInactive);
            var totalCount = await query.CountAsync();

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query = query.Where(c => c.Name.Contains(request.Keyword));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(c => c.IsActive == request.IsActive.Value);
            }

            if (request.Name != null)
            {
                query = query.Where(c => c.Name.Contains(request.Name));
            }

            var listRootCause = query.Select(x => new RootCauseModel
            {
                Id = x.Id,
                Description = x.Description,
                Name = x.Name,
                InsertedAt = x.InsertedAt,
                InsertedBy = x.InsertedBy.DisplayName,
                IsActive = x.IsActive,
                UpdatedAt = x.UpdatedAt,
                UpdatedBy = x.UpdatedBy.DisplayName
            });


            //Order
            if (string.IsNullOrEmpty(request.OrderBy))
            {
                listRootCause = listRootCause.OrderBy(o => o.Name);
            }
            else
            {
                listRootCause = listRootCause.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var results = await listRootCause.Skip(pageIndex * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();


            return new PaginatedResult<RootCauseModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                results
            );
        }
    }
}
