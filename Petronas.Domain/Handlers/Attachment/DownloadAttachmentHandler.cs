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
    public class DownloadAttachmentHandler : ICommandHandler<DownloadAttachmentCommand, AttachmentViewModel>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        #endregion

        #region Contructors

        public DownloadAttachmentHandler(IStorageUnitOfWork unitOfWork)
        {
            _storageUnitOfWork = unitOfWork;

        }

        #endregion

        #region Methods

        public async Task<AttachmentViewModel> ExecuteAsync(DownloadAttachmentCommand request)
        {
            var result = await _storageUnitOfWork.AttachmentRepository.GetQueryById(request.Id)
                .Select(n => new AttachmentViewModel
                {
                    Id = n.Id,
                    DocumentName = n.DocumentName,
                    DocumentType = n.DocumentType,
                    FileName = n.FileName,
                    FileType = n.Mime,
                    Url = n.DocumentUrl,
                    IsDeletable = n.IsDeleTable,
                    ContentFile = n.ContentFile,
                    ReferenceType = n.ReferenceType,
                    ReferenceId = n.ReferenceId
                })
                .FirstOrDefaultAsync();
            if (result != null && result.ContentFile != null)
            {
                return result;
            }
            else if (result != null && result.ContentFile == null)
            {
                result.ContentFile = BlobStorageHelper.GetItemFromAzureStorage(result.ReferenceId, result.Id);
                return result;
            }
            throw new Exception("Not Found Attachment");
        }

        #endregion
    }
}
