using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Helpers;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class AssignRoleToUserCommand : ICommand
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public Guid OpuId { get; set; }
    }
    public class AssignRoleToUserHandler : BaseHandler, ICommandHandler<AssignRoleToUserCommand, AppResult<bool>>
    {
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;

        public AssignRoleToUserHandler(PetronasUserManager userManager, PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<AppResult<bool>> ExecuteAsync(AssignRoleToUserCommand request)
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
            var allOpuIds = await unitOfWork.MDEnterpriseUserMappingRepository.GetQuery().Where(t => t.UserId == request.UserId).Select(t => t.MDEnterpriseId).ToListAsync();
            await UserHelper.AddUserRole(unitOfWork, request.UserId, request.RoleId);
            foreach (var opuId in allOpuIds)
            {
                await UserHelper.AddEnterpriseUserMapping(unitOfWork, request.UserId, opuId);
                await UserHelper.AddRoleGroupPropertyUserMapping(unitOfWork, role.Name, request.UserId, opuId, false);
            }
            await unitOfWork.SaveChangesAsync();
            return AppResult<bool>.Ok(true);
        }
    }
}
