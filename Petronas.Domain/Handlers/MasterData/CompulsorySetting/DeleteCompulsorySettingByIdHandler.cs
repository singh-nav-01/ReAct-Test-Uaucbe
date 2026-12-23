using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.CompulsorySetting
{
    public class DeleteCompulsorySettingByIdHandler : BaseHandler, ICommandHandler<DeleteCompulsorySettingByIdCommand, bool>
    {
        public DeleteCompulsorySettingByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteCompulsorySettingByIdCommand request)
        {
            var compulsorySetting = await unitOfWork.MDCompulsorySettingRepository.GetByIdAsync(request.Id);

            if (compulsorySetting == null)
                return false;

            unitOfWork.MDCompulsorySettingRepository.Delete(compulsorySetting);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
