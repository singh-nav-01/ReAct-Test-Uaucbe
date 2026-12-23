using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IAttachmentService
    {
        Task<Guid> UploadDocument(UploadDocumentCommand request);
        Task<Guid> UploadLinkToDocument(UploadLinkToDocumentCommand request);
        Task<PaginatedResult<AttachmentViewModel>> GetListAttachmentByListId(GetListAttachmentByListIdCommand request);
        Task<PaginatedResult<AttachmentViewModel>> GetListAttachmentByFilter(GetListAttachmentByFilterCommand request);
        Task<Guid> DeleteAttachment(DeleteAttachmentCommand request);
        Task<AttachmentViewModel> DownloadAttachment(DownloadAttachmentCommand request);
        Task<AttachmentViewModel> GetLastestAttachmentByReferenceId(GetLastestAttachmentByReferenceIdCommand request);
        Task<UploadViewDocumentResult> UploadViewDocumentAsync(UploadViewDocumentCommand request);
        Task<int> TriggerMigrationAttachmentAzureAsync(TriggerMigrationAttachmentAzureCommand request);
        Task<ThumbnailAttachmentViewModel> GetThumbnailAttachment(GetThumbnailAttachmentCommand cmd);

    }
}
