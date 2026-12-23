using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using MoreLinq;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.User;
using Petronas.Domain.Helpers;

namespace Petronas.Domain.Handlers.User
{
    public class FilterUserInformationHandler : BaseHandler, ICommandHandler<FilterUserCommand, PaginatedResult<UserInformationViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public FilterUserInformationHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IApplicationSignInManager signInManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<UserInformationViewModel>> ExecuteAsync(FilterUserCommand request)
        {
            var pageIndex = request.PageNumber;
            request.UserRoles = request.UserRoles ?? new List<Guid>();
            var query = unitOfWork.UserRepository.GetQuery(true).AsNoTracking();
            if (request.IncludeDeleted)
            {
                query = unitOfWork.UserRepository.GetQueryWithDeleted().AsNoTracking();
            }

            if (request.IsActive.HasValue)
                query = query.Where(c => c.IsActive == request.IsActive.Value);

            if (request.CredentialSourceId.HasValue)
                query = query.Where(c => c.CredentialSourceId == request.CredentialSourceId.Value);

            if (!string.IsNullOrEmpty(request.UserName))
                query = query.Where(c => c.UserName.Contains(request.UserName));

            if (!string.IsNullOrEmpty(request.Email))
                query = query.Where(c => c.Email.Contains(request.Email));

            if (!string.IsNullOrEmpty(request.FirstName))
                query = query.Where(c => c.FirstName.Contains(request.FirstName));

            if (!string.IsNullOrEmpty(request.LastName))
                query = query.Where(c => c.LastName.Contains(request.LastName));

            if (request.IsSystemAdmin.HasValue)
                query = query.Where(c => c.Roles.Any(a => a.Role.Name == Constant.UserRole.SystemAdministrator));

            if (request.UserRoles.Any())
                query = query.Where(c => c.Roles.Any(a => request.UserRoles.Contains(a.Role.Id)));

            var entity = query
                .Select(m => new UserInformationViewModel
                {
                    Id = m.Id,
                    UserName = m.UserName,
                    DisplayName = m.DisplayName,
                    Email = m.Email,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    LastLoginDate = m.LastLoginDate,
                    ListUserRoles = m.Roles.Select(s => s.Role.Name),
                    IsActive = m.IsActive,
                    CredentialSourceId = m.CredentialSourceId,
                    CredentialSource = m.CredentialSource.DomainName,
                    IsDeleted = m.IsDeleted
                });

            var totalCount = await entity.CountAsync();

            // Order By
            if (!string.IsNullOrEmpty(request.OrderBy))
                entity = entity.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                entity = entity.OrderBy(o => o.UserName);

            var result = await entity.Skip(pageIndex * request.PageSize)
                                     .Take(request.PageSize)
                                     .ToListAsync();

            return new PaginatedResult<UserInformationViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    result);
        }
    }
}
