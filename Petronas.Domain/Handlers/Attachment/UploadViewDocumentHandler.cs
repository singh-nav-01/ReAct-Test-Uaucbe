
using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Helpers;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class UploadViewDocumentHandler : ICommandHandler<UploadViewDocumentCommand>
    {
        private readonly IStorageUnitOfWork _storageUnitOfWork;
        private readonly IApplicationSignInManager _signInManager;

        public UploadViewDocumentHandler(IStorageUnitOfWork storageUnitOfWork, IApplicationSignInManager signInManager)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _signInManager = signInManager;

        }

        public Task ExecuteAsync(UploadViewDocumentCommand request)
        {
            // Get attachment.
            var attachment = request.Attachment;


            var attachmentId = Guid.NewGuid();
            // upload attachment to azure storage
            var isUploadBlob = BlobStorageHelper.CreateStorageBlob(Guid.Empty, attachmentId, attachment.Buffer);


            var entity = new Model.Entities.StorageAttachment
            {
                Id = attachmentId,
                FileName = attachment.Name,
                DocumentType = request.DocumentType,
                //ContentFile = attachment.Buffer,
                Mime = attachment.MediaType,
                IsDeleTable = true,
                InsertedById = _signInManager.CurrentUserId,
                UpdatedById = _signInManager.CurrentUserId,
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (isUploadBlob)
            {
                entity.IsAzureBlob = true;
                entity.ContentFile = null;
            }
            else
            {
                entity.IsAzureBlob = false;
                entity.ContentFile = attachment.Buffer;
            }

            _storageUnitOfWork.AttachmentRepository.Add(entity);
            _storageUnitOfWork.SaveChanges();


            return Task.FromResult(0);
        }

    }
}
