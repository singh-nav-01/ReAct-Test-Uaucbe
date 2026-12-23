using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Role;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class DeleteRoleByIdHandler : BaseHandler, ICommandHandler<DeleteRoleByIdCommand, bool>
    {
        public DeleteRoleByIdHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteRoleByIdCommand request)
        {
            var entity = await unitOfWork.RoleRepository.GetByIdAsync(request.Id);
            if (entity == null) return false; //no entity found

            unitOfWork.RoleRepository.Delete(entity);
            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
