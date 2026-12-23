using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class GetListAttachmentByListIdHandler : BaseHandler, ICommandHandler<GetListAttachmentByListIdCommand, PaginatedResult<AttachmentViewModel>>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        #endregion

        #region Constructor

        public GetListAttachmentByListIdHandler(IPetronasUnitOfWork unitOfWork, IStorageUnitOfWork storageUnitOfWork) : base(unitOfWork)
        {
            _storageUnitOfWork = storageUnitOfWork;
        }

        #endregion

        #region Methods

        public async Task<PaginatedResult<AttachmentViewModel>> ExecuteAsync(GetListAttachmentByListIdCommand request)
        {

            var attachments = _storageUnitOfWork.AttachmentRepository.GetQuery()
                .Where(x => request.ListAttachmentId.Contains(x.Id));

            var totalCount = await attachments.CountAsync();

            var originalAttachments = await attachments
                .OrderBy(a => a.InsertedAt)
                .Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .ToListAsync();

            // Find user ids related to attachment.
            var userIds = new HashSet<Guid>();

            foreach (var originalAttachment in originalAttachments)
            {
                userIds.Add(originalAttachment.UpdatedById);
                userIds.Add(originalAttachment.InsertedById);
            }

            var users = await unitOfWork.UserRepository.GetQueryWithDeleted()
                .Where(x => userIds.Contains(x.Id))
                .ToListAsync();

            var loadedAttachments = from originalAttachment in originalAttachments
                                    join inserter in users on originalAttachment.InsertedById equals inserter.Id into inserters
                                    from inserter in inserters.DefaultIfEmpty()
                                    join updater in users on originalAttachment.Id equals updater.Id into modifiers
                                    from updater in modifiers.DefaultIfEmpty()
                                    select new AttachmentViewModel
                                    {
                                        Id = originalAttachment.Id,
                                        DocumentName = originalAttachment.DocumentName,
                                        DocumentType = originalAttachment.DocumentType,
                                        FileName = originalAttachment.FileName,
                                        FileType = originalAttachment.Mime,
                                        Url = originalAttachment.DocumentUrl,
                                        IsDeletable = originalAttachment.IsDeleTable,
                                        InsertedAt = originalAttachment.InsertedAt,
                                        InsertedBy = inserter?.DisplayName,
                                        UpdatedAt = originalAttachment.UpdatedAt,
                                        UpdatedBy = updater?.DisplayName,
                                        ReferenceType = originalAttachment.ReferenceType,

                                    }
                ;

            return new PaginatedResult<AttachmentViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    loadedAttachments);
        }

        #endregion
    }
}
