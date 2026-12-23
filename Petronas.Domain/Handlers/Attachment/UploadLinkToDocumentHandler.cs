using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Attachment;
using System;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant;

namespace Petronas.Domain.Handlers.Attachment
{
    public class UploadLinkToDocumentHandler : ICommandHandler<UploadLinkToDocumentCommand, Guid>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        private readonly IApplicationSignInManager _signInManager;

        #endregion

        #region Constructor

        public UploadLinkToDocumentHandler(IStorageUnitOfWork storageUnitOfWork, IApplicationSignInManager signInManager)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _signInManager = signInManager;
        }

        #endregion

        #region Methods

        public async Task<Guid> ExecuteAsync(UploadLinkToDocumentCommand request)
        {
            var entity = new Model.Entities.StorageAttachment
            {
                Id = Guid.NewGuid(),
                AttachmentType = AttachmentType.LINK,
                DocumentName = request.Name,
                DocumentType = request.Type,
                DocumentUrl = request.URL,
                ReferenceId = request.ReferenceId,
                IsDeleTable = true,
                InsertedById = _signInManager.CurrentUserId,
                InsertedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _storageUnitOfWork.AttachmentRepository.Add(entity);
            await _storageUnitOfWork.SaveChangesAsync();
            return entity.Id;

        }

        #endregion
    }
}
