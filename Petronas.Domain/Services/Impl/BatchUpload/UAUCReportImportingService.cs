using Petronas.Core.Command;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Models;
using Petronas.Domain.Models.BatchUpload;
using Petronas.Domain.Services.BatchUpload;
using Petronas.Domain.ViewModel.BatchUpload;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.BatchUpload
{
    public class UAUCReportImportingService : BaseService, IUaucReportImportingService
    {
        public UAUCReportImportingService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {

        }

        public Task<UAUCReportWithChecklistViewModel> GenerateChecklistAsync(GenerateChecklistCommand command)
        {
            return commandProcessor.ProcessAsync<GenerateChecklistCommand, UAUCReportWithChecklistViewModel>(command);
        }

        public Task<ImportingItem> ImportingReadAsync(ImportingReadCommand command)
        {
            return commandProcessor.ProcessAsync<ImportingReadCommand, ImportingItem>(command);
        }

        public Task<bool> ImportCreateUpdateAsync(ImportCreateUpdateCommand command)
        {
            return commandProcessor.ProcessAsync<ImportCreateUpdateCommand, bool>(command);
        }

        public Task<UAUCReportWithChecklistViewModel> GenerateSapuraEnergyTemplateAsync(GenerateSapuraEnergyTemplateCommand command)
        {
            return commandProcessor.ProcessAsync<GenerateSapuraEnergyTemplateCommand, UAUCReportWithChecklistViewModel>(command);
        }

        public Task<UAUCReportWithChecklistViewModel> GenerateVelestoTemplateAsync(GenerateVelestoTemplateCommand command)
        {
            return commandProcessor.ProcessAsync<GenerateVelestoTemplateCommand, UAUCReportWithChecklistViewModel>(command);
        }

        public Task<ImportItemSapuraEnergy> ImportingSapuraEnergyAsync(ImportSapuraEnergyCommand command)
        {
            return commandProcessor.ProcessAsync<ImportSapuraEnergyCommand, ImportItemSapuraEnergy>(command);
        }

        public Task<ImportItemVelesto> ImportingVelestoAsync(ImportVelestoCommand command)
        {
            return commandProcessor.ProcessAsync<ImportVelestoCommand, ImportItemVelesto>(command);
        }

        public Task<bool> ProceedImportSapuraEnergyAsync(ProceedImportSapuraEnergyCommand command)
        {
            return commandProcessor.ProcessAsync<ProceedImportSapuraEnergyCommand, bool>(command);
        }

        public Task<bool> ProceedImportVelestoAsync(ProceedImportVelestoCommand command)
        {
            return commandProcessor.ProcessAsync<ProceedImportVelestoCommand, bool>(command);
        }
    }
}
