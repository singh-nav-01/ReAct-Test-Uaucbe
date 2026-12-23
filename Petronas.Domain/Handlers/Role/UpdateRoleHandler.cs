using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Role;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities.MasterData;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class UpdateRoleHandler : BaseHandler, ICommandHandler<UpdateRoleCommand, RoleViewModel>
    {
        private readonly PetronasRoleManager roleManager;
        private IApplicationSignInManager _signInManager;

        public UpdateRoleHandler(PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            this.roleManager = roleManager;
            _signInManager = signInManager;
        }

        public async Task<RoleViewModel> ExecuteAsync(UpdateRoleCommand request)
        {
            var role = await roleManager.FindByIdAsync(request.Id);

            if (role == null)
                return null;  //no entity found

            role.Name = request.Name;
            role.Description = request.Description;
            role.RoleAccessRightMappings = role.RoleAccessRightMappings.ToList();
            if (request.AccessRightIds.Count > 0)
            {
                //Remove AccessRight
                foreach (var accessRightMapping in role.RoleAccessRightMappings)
                {
                    if (request.AccessRightIds.All(x => x != accessRightMapping.MDAccessRightId))
                        accessRightMapping.IsDeleted = true;
                }
                //Add AccessRight
                foreach (var accessRightId in request.AccessRightIds)
                {
                    if (role.RoleAccessRightMappings.All(x => x.MDAccessRightId != accessRightId))
                    {
                        role.RoleAccessRightMappings.Add(new RoleAccessRightMapping
                        {
                            Id = Guid.NewGuid(),
                            RoleId = role.Id,
                            MDAccessRightId = accessRightId,
                            IsDeleted = false,
                            IsActive = true,
                            InsertedAt = DateTime.Now,
                            UpdatedAt = DateTime.Now,
                            InsertedById = _signInManager.CurrentUserId,
                            UpdatedById = _signInManager.CurrentUserId,
                        });
                    }
                }
            }

            if (request.IsActive.HasValue)
                role.IsActive = request.IsActive.Value;

            var result = await roleManager.UpdateAsync(role);

            if (result.Succeeded)
            {
                return new RoleViewModel
                {
                    Id = role.Id,
                    Name = role.Name
                };
            }

            throw new Exception("Unable to update the role, " + string.Join(", ", result.Errors));
        }
    }
}
