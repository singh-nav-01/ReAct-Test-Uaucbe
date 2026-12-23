using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Models;
using Petronas.Domain.Models.BatchUpload;
using Petronas.Domain.ViewModel.BatchUpload;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.BatchUpload
{
    public interface IUaucReportImportingService
    {
        Task<UAUCReportWithChecklistViewModel> GenerateChecklistAsync(GenerateChecklistCommand command);

        Task<ImportingItem> ImportingReadAsync(ImportingReadCommand command);

        Task<bool> ImportCreateUpdateAsync(ImportCreateUpdateCommand command);

        Task<UAUCReportWithChecklistViewModel> GenerateSapuraEnergyTemplateAsync(GenerateSapuraEnergyTemplateCommand command);

        Task<UAUCReportWithChecklistViewModel> GenerateVelestoTemplateAsync(GenerateVelestoTemplateCommand command);
       
        Task<ImportItemSapuraEnergy> ImportingSapuraEnergyAsync(ImportSapuraEnergyCommand command);

        Task<ImportItemVelesto> ImportingVelestoAsync(ImportVelestoCommand command);
        Task<bool> ProceedImportSapuraEnergyAsync(ProceedImportSapuraEnergyCommand command);
        Task<bool> ProceedImportVelestoAsync(ProceedImportVelestoCommand command);
    }
}
