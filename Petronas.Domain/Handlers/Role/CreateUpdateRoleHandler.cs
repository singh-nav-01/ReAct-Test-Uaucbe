using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Role;
using Petronas.Model.Entities.Identity;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class CreateUpdateRoleHandler : BaseHandler, ICommandHandler<CreateUpdateRoleCommand, bool>
    {
        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasRoleManager _roleManager;
        public CreateUpdateRoleHandler(PetronasRoleManager roleManager,
            IApplicationSignInManager signInManager,
            IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        public async Task<bool> ExecuteAsync(CreateUpdateRoleCommand request)
        {
            try
            {
                if (request.Id != null && request.Id != Guid.Empty)
                {
                    await this.UpdateRole(request);
                }
                else
                {
                    await this.CreateRole(request);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }

        }

        private async Task<bool> UpdateRole(CreateUpdateRoleCommand request)
        {
            try
            {
                var role = await _roleManager.FindByIdAsync(request.Id);
                if (role == null)
                {
                    throw new Exception("Not Found");
                }
                role.Name = request.Name;
                role.Description = request.Description;
                role.IsActive = request.IsActive;
                role.UpdatedAt = DateTime.Now;
                role.UpdatedById = _signInManager.CurrentUserId;
                var result = await _roleManager.UpdateAsync(role);
                if (result.Succeeded)
                {
                    return true;
                }
                throw new Exception("Save Fail");
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private async Task<bool> CreateRole(CreateUpdateRoleCommand request)
        {
            try
            {
                var currentDateTime = DateTime.Now;
                var currentUserId = _signInManager.CurrentUserId;
                var role = new ApplicationRole
                {
                    Id = Guid.NewGuid(),
                    Name = request.Name,
                    Description = request.Description,
                    IsActive = request.IsActive,
                    InsertedAt = currentDateTime,
                    UpdatedAt = currentDateTime,
                    InsertedById = currentUserId,
                    UpdatedById = currentUserId,
                };

                var result = await _roleManager.CreateAsync(role);
                if (result.Succeeded)
                {
                    return true;
                }
                throw new Exception("Save Fail");
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
