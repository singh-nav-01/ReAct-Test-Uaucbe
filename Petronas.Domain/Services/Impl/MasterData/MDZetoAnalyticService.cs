using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDZetoAnalyticService : BaseService, IMDZetoAnalyticService
    {
        #region Constructor

        public MDZetoAnalyticService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        #endregion

        public Task<UaucAnalyticZetoItemViewModel> GetByIdAsync(GetZetoByIdCommand command)
        {
            return commandProcessor.ProcessAsync<GetZetoByIdCommand, UaucAnalyticZetoItemViewModel>(command);
        }

        public Task<bool> UpdateAsync(UpdateZetoCommand command)
        {
            return commandProcessor.ProcessAsync<UpdateZetoCommand, bool>(command);
        }

        public Task<bool> DeleteByIdAsync(DeleteZetoByIdCommand command)
        {
            return commandProcessor.ProcessAsync<DeleteZetoByIdCommand, bool>(command);
        }

        public Task<PaginatedResult<UaucAnalyticZetoItemViewModel>> SearchUAUCAnalyticZetoAsync(SearchUaucAnalyticZetoCommand command)
        {
            return commandProcessor.ProcessAsync<SearchUaucAnalyticZetoCommand, PaginatedResult<UaucAnalyticZetoItemViewModel>>(command);
        }

        public Task<List<UaucAnalyticZetoItemViewModel>> GetAllZetoViolation(GetAllZetoViolationCommand command)
        {
            return commandProcessor.ProcessAsync<GetAllZetoViolationCommand, List<UaucAnalyticZetoItemViewModel>>(command);
        }
    }
}
