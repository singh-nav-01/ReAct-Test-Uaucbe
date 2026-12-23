using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UserRole
{
    public class GetUserRoleHandler : BaseHandler, ICommandHandler<GetByIdCommand, UserRoleViewModel>
    {
        public GetUserRoleHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<UserRoleViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;
            var includeInactive = await IsAdministratorRoleAsync();

            var result = await unitOfWork.RoleRepository.GetQuery(includeInactive)
                .Where(s => s.Id == id)
                .Select(e => new UserRoleViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    Description = e.Description
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
