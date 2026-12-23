using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDAccessRight
{

    public class UpdateMDAccessRightHandler : BaseHandler, ICommandHandler<UpdateMDAccessRightCommand, MDAccessRightViewModel>
    {
        public UpdateMDAccessRightHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<MDAccessRightViewModel> ExecuteAsync(UpdateMDAccessRightCommand request)
        {
            // validate
            var entity = await unitOfWork.MDAccessRightRepository.GetQuery(true).FirstOrDefaultAsync(x => x.Id == request.Id);
            if (entity == null)
                throw new ArgumentException(Constant.ErrorFromServer + "The Role Group Property does not exist.");

            entity.Name = request.Name;
            entity.Sequence = request.Sequence;
            entity.Description = request.Description;
            entity.Category = request.Category;
            entity.IsActive = request.IsActive;

            unitOfWork.MDAccessRightRepository.Update(entity);
            await unitOfWork.SaveChangesAsync();

            return new MDAccessRightViewModel { Id = entity.Id };
        }
    }
}