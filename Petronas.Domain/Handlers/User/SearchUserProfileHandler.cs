using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class SearchUserProfileHandler : BaseHandler, ICommandHandler<SearchCommand, PaginatedResult<UserViewModel>>
    {
        public SearchUserProfileHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<PaginatedResult<UserViewModel>> ExecuteAsync(SearchCommand request)
        {
            var pageIndex = request.PageNumber;

            var includeInactive = request.IncludeInactive
                                  && await IsAdministratorRoleAsync();
            var q = unitOfWork.UserRepository.GetQuery(includeInactive);

            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                q = q.Where(c => c.Email.Contains(request.Keyword));
            }

            var totalCount = await q.CountAsync();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                q = q.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                q = q.OrderBy(o => o.Email);

            var result = q
                .Skip(pageIndex * request.PageSize)
                .Take(request.PageSize)
                .AsEnumerable()
                .Select(m => new UserViewModel
                {
                    Id = m.Id,
                    CredentialSource = m.CredentialSourceId.HasValue ? m.CredentialSource.DomainName : string.Empty,
                    UserName = m.UserName,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    UserRole = string.Join(",", m.Roles.Select(n => n.Role.Name)),
                    LastLoginDate = m.LastLoginDate
                })
                .ToList();

            return new PaginatedResult<UserViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
