using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.RoleGroupProperty;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupProperty
{

    public class UpdateRoleGroupPropertyHandler : BaseHandler, ICommandHandler<UpdateRoleGroupPropertyCommand, RoleGroupPropertyViewModel>
    {
        public UpdateRoleGroupPropertyHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<RoleGroupPropertyViewModel> ExecuteAsync(UpdateRoleGroupPropertyCommand request)
        {
            // validate
            var entity = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true).FirstOrDefaultAsync(x => x.Id == request.Id);
            if (entity == null)
                throw new ArgumentException(Constant.ErrorFromServer + "The Role Group Property does not exist.");

            entity.Name = request.Name;
            entity.Description = request.Description;
            entity.MDLocationId = request.MdLocationId.FirstOrDefault();
            entity.IsActive = request.IsActive;

            unitOfWork.MDRoleGroupPropertyRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return new RoleGroupPropertyViewModel { Id = entity.Id };
        }
    }
}