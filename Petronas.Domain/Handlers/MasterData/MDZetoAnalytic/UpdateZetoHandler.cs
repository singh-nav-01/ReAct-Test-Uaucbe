using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UpdateZetoHandler : BaseHandler, ICommandHandler<UpdateZetoCommand, bool>
    {
        #region Constructor

        public UpdateZetoHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        #endregion

        public async Task<bool> ExecuteAsync(UpdateZetoCommand request)
        {
            var entity = await unitOfWork.UAUCAnalyticZetoRepository.GetQuery().FirstOrDefaultAsync(m => m.Id == request.Id);
            if (entity == null) return false;  //no entity found

            //update data
            entity.ZetoDescription = request.Description;
            entity.IsActiveMisc = request.IsActiveMisc;
            if (request.ImageEdited)
                entity.Image = request.ImageAttachment;
            if (request.MiscImageEdited)
                entity.MiscImage = request.MiscImageAttachment;

            unitOfWork.UAUCAnalyticZetoRepository.Update(entity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
