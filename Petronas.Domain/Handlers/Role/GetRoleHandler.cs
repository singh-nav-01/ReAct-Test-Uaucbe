using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Common;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Role
{
    public class GetRoleHandler : BaseHandler, ICommandHandler<GetByIdCommand, RoleViewModel>
    {
        private readonly PetronasRoleManager _roleManager;

        public GetRoleHandler(PetronasRoleManager roleManager, IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
            _roleManager = roleManager;
        }

        public async Task<RoleViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var role = await _roleManager.FindByIdAsync(request.Id);

            if (role == null)
                return null;

            var listAccessRight = await unitOfWork.MDAccessRightRepository.GetQuery().Select(x => new KeyValueViewModel
            {
                Id = x.Id.ToString(),
                Name = x.Name,
            }).ToListAsync();

            return new RoleViewModel
            {
                Id = role.Id,
                Name = role.Name,
                Description = role.Description,
                AccessRightIds = role.RoleAccessRightMappings.Select(x => x.MDAccessRightId).ToList(),
                ListAccessRight = listAccessRight,
                IsActive = role.IsActive
            };
        }
    }
}
