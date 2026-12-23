using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class IncidenttService : BaseService, IIncidentService
    {
        public IncidenttService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<int> SyncUhseIncident(SyncUhseIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<SyncUhseIncidentCommand, int>(request);
        }

        public Task<int> SyncEdhIncident(SyncEdhIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<SyncEdhIncidentCommand, int>(request);
        }

        public Task<PaginatedResult<IncidentViewModel>> SearchAsync(SearchIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<SearchIncidentCommand, PaginatedResult<IncidentViewModel>>(request);
        }

        public Task<UploadIncidentViewModel> UploadAsync(UploadIncidentCommand request)
        {
            return commandProcessor.ProcessAsync<UploadIncidentCommand, UploadIncidentViewModel>(request);
        }
    }
}
