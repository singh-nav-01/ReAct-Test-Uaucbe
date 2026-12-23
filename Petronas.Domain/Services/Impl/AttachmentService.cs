using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class AttachmentService : BaseService, IAttachmentService
    {
        public AttachmentService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<Guid> DeleteAttachment(DeleteAttachmentCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteAttachmentCommand, Guid>(request);
        }

        public Task<AttachmentViewModel> DownloadAttachment(DownloadAttachmentCommand request)
        {
            return commandProcessor.ProcessAsync<DownloadAttachmentCommand, AttachmentViewModel>(request);
        }

        public Task<AttachmentViewModel> GetLastestAttachmentByReferenceId(GetLastestAttachmentByReferenceIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetLastestAttachmentByReferenceIdCommand, AttachmentViewModel>(request);
        }

        public Task<PaginatedResult<AttachmentViewModel>> GetListAttachmentByListId(GetListAttachmentByListIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetListAttachmentByListIdCommand, PaginatedResult<AttachmentViewModel>>(request);
        }

        public Task<PaginatedResult<AttachmentViewModel>> GetListAttachmentByFilter(GetListAttachmentByFilterCommand request)
        {
            return commandProcessor.ProcessAsync<GetListAttachmentByFilterCommand, PaginatedResult<AttachmentViewModel>>(request);
        }

        public Task<Guid> UploadDocument(UploadDocumentCommand request)
        {
            return commandProcessor.ProcessAsync<UploadDocumentCommand, Guid>(request);
        }

        public Task<Guid> UploadLinkToDocument(UploadLinkToDocumentCommand request)
        {
            return commandProcessor.ProcessAsync<UploadLinkToDocumentCommand, Guid>(request);
        }

        public virtual Task<UploadViewDocumentResult> UploadViewDocumentAsync(UploadViewDocumentCommand request)
        {

            commandProcessor.ProcessAsync(request);

            return Task.FromResult(new UploadViewDocumentResult(HttpStatusCode.OK, null));
        }
        public Task<int> TriggerMigrationAttachmentAzureAsync(TriggerMigrationAttachmentAzureCommand request)
        {

            return commandProcessor.ProcessAsync<TriggerMigrationAttachmentAzureCommand, int>(request);
        }

        public Task<ThumbnailAttachmentViewModel> GetThumbnailAttachment(GetThumbnailAttachmentCommand cmd)
        {
            return commandProcessor.ProcessAsync<GetThumbnailAttachmentCommand, ThumbnailAttachmentViewModel>(cmd);
        }
    }
}
