using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class GetUserHandler : BaseHandler, ICommandHandler<GetByIdCommand, UserViewModel>
    {
        public GetUserHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<UserViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;
            var includeInactive = await IsAdministratorRoleAsync();

            var result = await unitOfWork.UserRepository.GetQuery(includeInactive)
                .Where(s => s.Id == id)
                .Select(e => new
                {
                    Id = e.Id,
                    CredentialSource = e.CredentialSource.DomainName,
                    UserName = e.UserName,
                    FirstName = e.FirstName,
                    LastName = e.LastName,
                    DisplayName = e.DisplayName,
                    Email = e.Email,
                    UserRoles = e.Roles.Select(n => n.Role.Name),
                    LastLoginDate = e.LastLoginDate
                })
                .FirstOrDefaultAsync();

            return new UserViewModel
            {
                Id = result.Id,
                CredentialSource = result.CredentialSource,
                UserName = result.UserName,
                FirstName = result.FirstName,
                LastName = result.LastName,
                DisplayName = result.DisplayName,
                Email = result.Email,
                UserRole = string.Join(",", result.UserRoles),
                LastLoginDate = result.LastLoginDate
            };
        }
    }
}
