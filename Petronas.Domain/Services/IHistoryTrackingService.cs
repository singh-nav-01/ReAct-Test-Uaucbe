using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.HistoryTracking;
using Petronas.Domain.ViewModel.HistoryTracking;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IHistoryTrackingService
    {
        Task<PaginatedResult<HistoryTrackingViewModel>> GetAsync(GetMultipleHistoryTrackingsCommand request);
    }
}