

using Petronas.Domain.Commands.AccessRight;
using Petronas.Domain.ViewModel.Attachment;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDAccessRightService
    {
        //Facility Report
        Task<AttachmentViewModel> ImportExcelMdAccessRight(ImportExcelMDAccessRightCommand request);

        Task<AttachmentViewModel> ExportExcelMdAccessRight(ExportExcelMDAccessRightCommand request);
    }
}
