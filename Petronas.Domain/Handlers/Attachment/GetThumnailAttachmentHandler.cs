using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class GetThumnailAttachmentHandler : ICommandHandler<GetThumbnailAttachmentCommand, ThumbnailAttachmentViewModel>
    {
        private readonly IStorageUnitOfWork _storageUnitOfWork;

        public GetThumnailAttachmentHandler(IStorageUnitOfWork storageUnitOfWork)
        {
            _storageUnitOfWork = storageUnitOfWork;
        }

        public async Task<ThumbnailAttachmentViewModel> ExecuteAsync(GetThumbnailAttachmentCommand request)
        {
            var thumbnailViewModel = await _storageUnitOfWork.AttachmentRepository.GetQuery(d => d.Id == request.AttachmentId)
                .Select(d => new ThumbnailAttachmentViewModel
                {
                    Id = d.Id,
                    ReferenceId = d.ReferenceId,
                    FileName = d.FileName,
                    ThumbnailPhoto = d.ContentFile
                })
                .FirstOrDefaultAsync();

            if (thumbnailViewModel != null && thumbnailViewModel.ThumbnailPhoto != null)
            {
                return thumbnailViewModel;
            }
            else if (thumbnailViewModel != null && thumbnailViewModel.ThumbnailPhoto == null)
            {
                thumbnailViewModel.ThumbnailPhoto = BlobStorageHelper.GetItemFromAzureStorage(thumbnailViewModel.ReferenceId, thumbnailViewModel.Id);
                return thumbnailViewModel;
            }
            throw new Exception("Not Found Attachment");
        }
    }
}
