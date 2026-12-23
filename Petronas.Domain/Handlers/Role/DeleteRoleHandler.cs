using Petronas.Core.Command;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class DeleteRoleHandler : ICommandHandler<DeleteByIdCommand, RoleViewModel>
    {
        private readonly PetronasRoleManager _roleManager;

        public DeleteRoleHandler(PetronasRoleManager roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<RoleViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var u = await _roleManager.FindByIdAsync(request.Id);

            if (u == null)
            {
                return null;    //role not found
            }

            var result = await _roleManager.DeleteAsync(u);

            if (result.Succeeded)
            {
                return new RoleViewModel
                {
                    Id = u.Id
                };
            }

            throw new Exception("Unable to delete the role, " + string.Join(", ", result.Errors));
        }
    }
}
