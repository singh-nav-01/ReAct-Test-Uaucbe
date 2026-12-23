using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.Identity;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class CreateRoleHandler : BaseHandler, ICommandHandler<CreateRoleCommand, RoleViewModel>
    {
        private readonly PetronasRoleManager _roleManager;

        public CreateRoleHandler(PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _roleManager = roleManager;
        }


        public async Task<RoleViewModel> ExecuteAsync(CreateRoleCommand request)
        {
            var id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id;
            var role = new ApplicationRole
            {
                Id = id,
                Name = request.Name,
                IsActive = !request.IsActive.HasValue || request.IsActive.Value,  //default to true
                InsertedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
            };

            var result = await _roleManager.CreateAsync(role);

            if (result.Succeeded)
            {
                return new RoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name
                };
            }

            throw new Exception("Unable to register a  new role, " + string.Join(", ", result.Errors));
        }
    }
}
