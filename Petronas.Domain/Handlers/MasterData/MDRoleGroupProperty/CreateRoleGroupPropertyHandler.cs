using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupProperty
{

    public class CreateRoleGroupPropertyHandler : BaseHandler, ICommandHandler<CreateRoleGroupPropertyCommand, RoleGroupPropertyViewModel>
    {
        private readonly IApplicationSignInManager _signInManager;
        public CreateRoleGroupPropertyHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) : base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<RoleGroupPropertyViewModel> ExecuteAsync(CreateRoleGroupPropertyCommand request)
        {
            var opuId = _signInManager.ListSelectedOpuIds.FirstOrDefault();

            //if (opuId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect user opu. Please try again!");


            var role = await unitOfWork.RoleRepository.GetQuery().FirstOrDefaultAsync(x => x.Id == request.RoleId);

            Guid? mdLocationId = request.MdLocationId.FirstOrDefault();
            if (mdLocationId == Guid.Empty)
            {
                mdLocationId = (Guid?)null;
            }

            if (mdLocationId != null)
            {
                if (role != null && role.MDRoleGroupProperties != null && !role.MDRoleGroupProperties.Any(x => x.MDLocationId == mdLocationId && x.RoleId == request.RoleId && x.MDEnterpriseId == opuId))
                {
                    //Create RoleGroupProperty
                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = Guid.NewGuid(),
                        Name = request.Name,
                        Description = request.Description,
                        RoleId = role.Id,
                        MDEnterpriseId = opuId,
                        MDLocationId = mdLocationId,
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                    await unitOfWork.SaveChangesAsync();
                    return new RoleGroupPropertyViewModel { Id = roleGroupProperty.Id };
                }
            }
            else
            {
                if (role != null && role.MDRoleGroupProperties != null && !role.MDRoleGroupProperties.Any(x => x.MDLocationId == null && x.RoleId == request.RoleId && x.MDEnterpriseId == opuId))
                {
                    //Create RoleGroupProperty
                    var roleGroupProperty = new Model.Entities.MDRoleGroupProperty
                    {
                        Id = Guid.NewGuid(),
                        Name = request.Name,
                        Description = request.Description,
                        RoleId = role.Id,
                        MDEnterpriseId = opuId,
                        MDLocationId = mdLocationId,
                        IsActive = true,
                    };

                    role.MDRoleGroupProperties.Add(roleGroupProperty);
                    await unitOfWork.SaveChangesAsync();
                    return new RoleGroupPropertyViewModel { Id = roleGroupProperty.Id };
                }
            }

            return null;
        }
    }
}
