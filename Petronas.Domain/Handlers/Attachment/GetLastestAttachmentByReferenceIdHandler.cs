using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class GetLastestAttachmentByReferenceIdHandler : ICommandHandler<GetLastestAttachmentByReferenceIdCommand, AttachmentViewModel>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        #endregion

        #region Constructor

        public GetLastestAttachmentByReferenceIdHandler(IStorageUnitOfWork unitOfWork)
        {
            _storageUnitOfWork = unitOfWork;
        }

        #endregion

        #region Methods

        public async Task<AttachmentViewModel> ExecuteAsync(GetLastestAttachmentByReferenceIdCommand request)
        {
            var result = await _storageUnitOfWork.AttachmentRepository.GetQuery()
                .Where(a => a.ReferenceId == request.Id)
                .OrderByDescending(a => a.InsertedAt)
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
                    ReferenceType = n.ReferenceType
                })
                .FirstOrDefaultAsync();

            if (result != null) return result;

            throw new Exception("Not Found Attachment");
        }

        #endregion
    }
}
