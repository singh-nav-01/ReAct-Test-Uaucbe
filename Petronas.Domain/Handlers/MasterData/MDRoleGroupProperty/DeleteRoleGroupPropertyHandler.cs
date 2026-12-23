using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDRoleGroupProperty
{

    public class DeleteRoleGroupPropertyHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, RoleGroupPropertyViewModel>
    {
        public DeleteRoleGroupPropertyHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<RoleGroupPropertyViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.MDRoleGroupPropertyRepository.GetQuery(true).SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null) return null;  //no entity found

            entity.IsDeleted = true;
            await unitOfWork.SaveChangesAsync();

            return new RoleGroupPropertyViewModel();
        }
    }
}