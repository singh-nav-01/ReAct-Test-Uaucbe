using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class ManHourService : BaseService, IManHourService
    {
        public ManHourService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<PaginatedResult<ManHourViewModel>> SearchAsync(SearchManHourCommand request)
        {
            return commandProcessor.ProcessAsync<SearchManHourCommand, PaginatedResult<ManHourViewModel>>(request);
        }

        public Task<UploadManHourViewModel> UploadAsync(UploadManHourCommand request)
        {
            return commandProcessor.ProcessAsync<UploadManHourCommand, UploadManHourViewModel>(request);
        }
    }
}
