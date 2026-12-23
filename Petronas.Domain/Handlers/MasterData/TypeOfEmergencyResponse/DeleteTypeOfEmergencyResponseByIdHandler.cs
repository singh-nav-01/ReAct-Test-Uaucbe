using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfEmergencyResponse
{
    public class DeleteTypeOfEmergencyResponseByIdHandler : BaseHandler, ICommandHandler<DeleteTypeOfEmergencyResponseByIdCommand, bool>
    {
        public DeleteTypeOfEmergencyResponseByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteTypeOfEmergencyResponseByIdCommand request)
        {
            var typeOfEmergencyResponse = await unitOfWork.MDTypeOfEmergencyResponseRepository.GetByIdAsync(request.Id);

            if (typeOfEmergencyResponse == null)
                return false;

            unitOfWork.MDTypeOfEmergencyResponseRepository.Delete(typeOfEmergencyResponse);

            await unitOfWork.SaveChangesAsync();

            return true;
        }
    }
}
