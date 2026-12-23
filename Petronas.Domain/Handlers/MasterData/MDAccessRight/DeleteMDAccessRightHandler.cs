using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDAccessRight
{
    public class DeleteMDAccessRightHandler : BaseHandler, ICommandHandler<DeleteByIdCommand, MDAccessRightViewModel>
    {
        public DeleteMDAccessRightHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<MDAccessRightViewModel> ExecuteAsync(DeleteByIdCommand request)
        {
            var entity = await unitOfWork.MDAccessRightRepository.GetQuery(true).SingleOrDefaultAsync(i => i.Id == request.Id);

            if (entity == null) return null;  //no entity found

            entity.IsDeleted = true;
            await unitOfWork.SaveChangesAsync();

            return new MDAccessRightViewModel();
        }
    }
}