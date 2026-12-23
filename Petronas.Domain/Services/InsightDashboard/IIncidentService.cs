using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IIncidentService
    {
        Task<int> SyncUhseIncident(SyncUhseIncidentCommand request);
        Task<int> SyncEdhIncident(SyncEdhIncidentCommand request);
        Task<PaginatedResult<IncidentViewModel>> SearchAsync(SearchIncidentCommand request);
        Task<UploadIncidentViewModel> UploadAsync(UploadIncidentCommand request);
    }
}
