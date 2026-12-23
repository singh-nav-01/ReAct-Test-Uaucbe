using Petronas.Domain.Commands.MasterData.LatestTimestamp;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface ILatestTimestampService
    {
        Task<LatestTimestampViewModel> GetLatestTimestampAsync(LatestTimestampCommand request);
    }
}
