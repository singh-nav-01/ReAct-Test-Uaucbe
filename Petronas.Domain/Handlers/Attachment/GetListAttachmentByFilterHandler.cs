
using Petronas.Core.Command;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.Attachment;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class GetListAttachmentByFilterHandler : BaseHandler, ICommandHandler<GetListAttachmentByFilterCommand, PaginatedResult<AttachmentViewModel>>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        private readonly IPetronasUnitOfWork _unitOfWork;

        #endregion

        #region Constructor

        public GetListAttachmentByFilterHandler(IStorageUnitOfWork storageUnitOfWork, IPetronasUnitOfWork unitOfWork)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _unitOfWork = unitOfWork;
        }

        public PaginatedResult<AttachmentViewModel> Execute(GetListAttachmentByFilterCommand request)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Methods

        public async Task<PaginatedResult<AttachmentViewModel>> ExecuteAsync(GetListAttachmentByFilterCommand request)
        {
            // Get attachments list.
            var attachments = _storageUnitOfWork.AttachmentRepository.GetQuery(t => !t.IsDeleted);

            // Reference type is defined.
            if (!string.IsNullOrEmpty(request.ReferenceType))
                attachments = attachments.Where(m => m.ReferenceType == request.ReferenceType);

            // Reference id has been specified.
            if (request.ReferenceId.HasValue)
                attachments = attachments.Where(x => x.ReferenceId == request.ReferenceId.Value);

            // Attachment type has been specified.
            if (!string.IsNullOrEmpty(request.AttachmentType))
                attachments = attachments.Where(m => m.DocumentType == request.AttachmentType);

            // Attachment name has been specified.
            if (!string.IsNullOrEmpty(request.AttachmentName))
                attachments = attachments.Where(m => m.FileName.Contains(request.AttachmentName));

            // Count total number of attachment meets the requirement.
            var totalCount = await attachments.CountAsync();

            // Get the conditions satisfied records to memory.
            var query = await attachments
                .Select(x => new
                {
                    x.Id,
                    x.DocumentName,
                    x.DocumentType,
                    x.FileName,
                    x.Mime,
                    x.DocumentUrl,
                    x.IsDeleTable,
                    x.InsertedAt,
                    x.InsertedById,
                    x.UpdatedById,
                    x.UpdatedAt,
                    x.ReferenceType
                }).ToListAsync();

            // Base on the attachments. Enlist every user that needs to be queried.
            var userIds = new HashSet<Guid>();
            foreach (var originalAttachment in query)
            {
                userIds.Add(originalAttachment.InsertedById);
                userIds.Add(originalAttachment.UpdatedById);
            }

            // Get user related to queried attachments. 
            var users = await _unitOfWork.UserRepository
                .GetQueryWithDeleted()
                .Where(x => userIds.Contains(x.Id))
                .Select(x => new { Id = x.Id, DisplayName = x.DisplayName })
                .ToListAsync();


            // Initialize load result.
            var loadedAttachments = from originalAttachment in query
                                    join inserter in users on originalAttachment.InsertedById equals inserter.Id into inserters
                                    from inserter in inserters.DefaultIfEmpty()
                                    join updater in users on originalAttachment.UpdatedById equals updater.Id into modifiers
                                    from modifier in modifiers.DefaultIfEmpty()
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
                                        UpdatedBy = modifier?.DisplayName,
                                        ReferenceType = originalAttachment.ReferenceType
                                    };

            //should be ordered
            if (!string.IsNullOrEmpty(request.OrderBy))
                loadedAttachments = loadedAttachments.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                loadedAttachments = loadedAttachments.OrderByDescending(o => o.InsertedAt);

            // Cast enumerable to list.
            var lstAttachments = loadedAttachments.ToList();

            // Get paginated attachments from attachment storage. 
            var result = lstAttachments
                .Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize);

            return new PaginatedResult<AttachmentViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }

        #endregion
    }
}