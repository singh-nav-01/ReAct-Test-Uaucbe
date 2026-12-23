using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UserRole
{
    public class SearchUserRoleHandler : BaseHandler,
        ICommandHandler<SearchCommand, PaginatedResult<UserRoleViewModel>>
    {
        public SearchUserRoleHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<PaginatedResult<UserRoleViewModel>> ExecuteAsync(SearchCommand request)
        {
            var pageIndex = request.PageNumber;

            var includeInactive = request.IncludeInactive
                                  && await IsAdministratorRoleAsync();

            var q = unitOfWork.RoleRepository.GetQuery(includeInactive);
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                q = q.Where(c => c.Name.Contains(request.Keyword));
            }

            var totalCount = await q.CountAsync();

            var query = q
                .Select(e => new UserRoleViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description
                });

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(o => o.Name);

            var result = await query
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            return new PaginatedResult<UserRoleViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}