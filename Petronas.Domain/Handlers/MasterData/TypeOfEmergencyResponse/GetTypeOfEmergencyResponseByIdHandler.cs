using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.TypeOfEmergencyResponse
{
    public class GetTypeOfEmergencyResponseByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDTypeOfEmergencyResponseViewModel>
    {
        public GetTypeOfEmergencyResponseByIdHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<MDTypeOfEmergencyResponseViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var typeOfEmergencyResponse = await unitOfWork.MDTypeOfEmergencyResponseRepository.GetQuery(true)
                                .Where(x => x.Id == request.Id)
                                .FirstOrDefaultAsync();

            return typeOfEmergencyResponse != null ? new MDTypeOfEmergencyResponseViewModel
            {
                Id = typeOfEmergencyResponse.Id,
                Name = typeOfEmergencyResponse.Name,
                Description = typeOfEmergencyResponse.Description,
                UpdatedAt = typeOfEmergencyResponse.UpdatedAt,
                UpdatedBy = typeOfEmergencyResponse.UpdatedBy.DisplayName,
                IsActive = typeOfEmergencyResponse.IsActive,
            } : null;
        }
    }
}
