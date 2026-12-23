using Petronas.Core.Command;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Attachment;
using Petronas.Domain.ViewModel.MasterData;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDAccessRightService : CrudServiceBase<MDAccessRightViewModel, CreateMDAccessRightCommand, UpdateMDAccessRightCommand, SearchCommand>, IMDAccessRightService
    {
        public MDAccessRightService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<AttachmentViewModel> ImportExcelMdAccessRight(ImportExcelMDAccessRightCommand request)
        {
            return commandProcessor.ProcessAsync<ImportExcelMDAccessRightCommand, AttachmentViewModel>(request);
        }

        public Task<AttachmentViewModel> ExportExcelMdAccessRight(ExportExcelMDAccessRightCommand request)
        {
            return commandProcessor.ProcessAsync<ExportExcelMDAccessRightCommand, AttachmentViewModel>(request);
        }
    }
}