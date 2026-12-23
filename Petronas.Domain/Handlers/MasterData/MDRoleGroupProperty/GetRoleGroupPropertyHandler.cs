using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupProperty
{


    public class GetRoleGroupPropertyHandler : BaseHandler, ICommandHandler<GetByIdCommand, RoleGroupPropertyViewModel>
    {
        public GetRoleGroupPropertyHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<RoleGroupPropertyViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var id = request.Id;

            var viewModel = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true)
                .Where(s => s.Id == id)
                .Select(e => new RoleGroupPropertyViewModel
                {
                    Id = e.Id,
                    Name = e.Name,
                    RoleId = e.RoleId,
                    Description = e.Description,
                    LocationName = e.MdLocation.Name,
                    MdLocationId = e.MDLocationId,
                    RoleName = e.Role.Name,
                    UpdatedAt = e.UpdatedAt,
                    UpdatedBy = e.UpdatedBy.DisplayName,
                    IsActive = e.IsActive
                })
                .FirstOrDefaultAsync();

            return viewModel;
        }
    }
}