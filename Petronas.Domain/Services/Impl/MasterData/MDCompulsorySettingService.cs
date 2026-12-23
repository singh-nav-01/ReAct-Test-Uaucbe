using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.CompulsorySetting;
using Petronas.Domain.ViewModel.MasterData.CompulsorySetting;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDCompulsorySettingService : BaseService, IMDCompulsorySettingService
    {
        public MDCompulsorySettingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateCompulsorySettingCommand request)
        {
            return commandProcessor.ProcessAsync<CreateCompulsorySettingCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdateCompulsorySettingCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateCompulsorySettingCommand, bool>(request);
        }

        public Task<bool> DeleteByIdAsync(DeleteCompulsorySettingByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteCompulsorySettingByIdCommand, bool>(request);
        }

        public Task<MDCompulsorySettingViewModel> GetByIdAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDCompulsorySettingViewModel>(request);
        }

        public Task<PaginatedResult<MDCompulsorySettingViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDCompulsorySettingViewModel>>(request);
        }
    }
}
