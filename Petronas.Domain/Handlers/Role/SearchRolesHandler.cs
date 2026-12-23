using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class SearchRolesHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<RoleViewModel>>
    {
        private readonly PetronasRoleManager roleManager;

        public SearchRolesHandler(PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            this.roleManager = roleManager;
        }

        public async Task<PaginatedResult<RoleViewModel>> ExecuteAsync(SearchCommand request)
        {
            var pageIndex = request.PageNumber;

            var repository = unitOfWork.RoleRepository;
            var q = repository.GetQuery(true);

            // Search
            if (!string.IsNullOrWhiteSpace(request.Keyword))
                q = q.Where(c => c.Name.Contains(request.Keyword));

            if (request.IsActive.HasValue)
                q = q.Where(c => c.IsActive == request.IsActive.Value);

            var totalCount = await q.CountAsync();

            var query = q.Select(role => new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                NumberOfUsers = role.Users.Count,
                IsActive = role.IsActive,
                InsertedAt = role.InsertedAt
            });

            // Order By
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var results = await query.Skip(pageIndex * request.PageSize).Take(request.PageSize).ToListAsync();

            return new PaginatedResult<RoleViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    results);
        }
    }
}
