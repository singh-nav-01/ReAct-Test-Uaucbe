using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Helpers;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class RemoveRoleUserCommand : ICommand
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public Guid OpuId { get; set; }
    }
    public class RemoveRoleUserHandler : BaseHandler, ICommandHandler<RemoveRoleUserCommand, AppResult<bool>>
    {
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;

        public RemoveRoleUserHandler(PetronasUserManager userManager, PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<AppResult<bool>> ExecuteAsync(RemoveRoleUserCommand request)
        {
            var user = unitOfWork.UserRepository.GetById(request.UserId);
            if (user == null)
            {
                return AppResult<bool>.Fail("User not found");
            }
            var role = unitOfWork.RoleRepository.GetById(request.RoleId);
            if (role == null)
            {
                return AppResult<bool>.Fail("Role not found");
            }
            await UserHelper.AddEnterpriseUserMapping(unitOfWork, request.UserId, request.OpuId);
            await UserHelper.AddUserRole(unitOfWork, request.UserId, request.RoleId);
            await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role.Name, request.UserId, request.OpuId, false);
            await unitOfWork.SaveChangesAsync();
            return AppResult<bool>.Ok(true);
        }
    }
}
