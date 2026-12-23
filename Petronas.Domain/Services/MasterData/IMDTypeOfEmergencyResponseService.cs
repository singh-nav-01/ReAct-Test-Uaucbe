using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IMDTypeOfEmergencyResponseService
    {
        Task<PaginatedResult<MDTypeOfEmergencyResponseViewModel>> SearchAsync(SearchCommand request);
        Task<bool> CreateAsync(CreateTypeOfEmergencyResponseCommand request);
        Task<bool> UpdateAsync(UpdateTypeOfEmergencyResponseCommand request);
        Task<MDTypeOfEmergencyResponseViewModel> GetByIdAsync(GetByIdCommand request);
        Task<bool> DeleteByIdAsync(DeleteTypeOfEmergencyResponseByIdCommand request);
    }
}
