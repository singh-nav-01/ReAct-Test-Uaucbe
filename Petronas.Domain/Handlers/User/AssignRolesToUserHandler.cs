using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Role;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.User
{
    public class AssignRolesToUserHandler : BaseHandler, ICommandHandler<AssignRolesToUserCommand, int>
    {
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;

        public AssignRolesToUserHandler(PetronasUserManager userManager, PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public async Task<int> ExecuteAsync(AssignRolesToUserCommand request)
        {
            int totalAdded = 0;
            foreach (var roleId in request.Roles)
            {
                var role = await _roleManager.FindByIdAsync(roleId);

                if (role == null) //role does not exist
                {
                    throw new ArgumentException($"Role does not exist: '{roleId}'");
                }

                var isInRole = await _userManager.IsInRoleAsync(request.UserId, role.Name);

                if (isInRole)
                {
                    continue;
                }

                var result = await _userManager.AddToRoleAsync(request.UserId, role.Name);
                if (result.Succeeded)
                {
                    totalAdded++;
                }
            }
            return totalAdded;
        }
    }
}
