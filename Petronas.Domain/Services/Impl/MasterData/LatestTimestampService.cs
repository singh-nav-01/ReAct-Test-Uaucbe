using Petronas.Core.Command;
using Petronas.Domain.Commands.MasterData.LatestTimestamp;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class LatestTimestampService : BaseService, ILatestTimestampService
    {
        public LatestTimestampService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<LatestTimestampViewModel> GetLatestTimestampAsync(LatestTimestampCommand request)
        {
            return commandProcessor.ProcessAsync<LatestTimestampCommand, LatestTimestampViewModel>(request);
        }


    }
}
