using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data;
using Petronas.Data.Helper;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.Attachment;
using Petronas.Domain.Helpers;
using Petronas.Domain.Services;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.Attachment
{
    public class UploadDocumentHandler : ICommandHandler<UploadDocumentCommand, Guid>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        private readonly IPetronasUnitOfWork _unitOfWork;

        private readonly IApplicationSignInManager _signInManager;
        private readonly ILogRequestService _logRequestService;

        #endregion

        #region Constructors

        public UploadDocumentHandler(IStorageUnitOfWork storageUnitOfWork, IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, ILogRequestService logRequestService)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
            _logRequestService = logRequestService;
        }

        #endregion

        #region Methods

        public async Task<Guid> ExecuteAsync(UploadDocumentCommand request)
        {
            // Get current user id.
            var userId = _signInManager.CurrentUserId;
            try
            {
                var attachmentId = Guid.NewGuid();

                // upload attachment to azure storage
                var isUploadBlob = await BlobStorageHelper.CreateStorageBlobAsync(request.ReferenceId, attachmentId, request.FileData);

                var entity = new StorageAttachment
                {
                    Id = attachmentId,
                    //AttachmentType = AttachmentType.DOCUMENT,
                    DocumentName = request.Name,
                    DocumentType = request.Type,
                    FileName = request.FileName,
                    //ContentFile = request.FileData,
                    Extension = request.FileExtension,
                    Mime = request.FileType,
                    ReferenceId = request.ReferenceId,
                    IsDeleTable = request.IsDeletable,
                    ReferenceType = request.ReferenceType,
                    InsertedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    InsertedById = userId,
                    UpdatedById = userId,
                };

                if (isUploadBlob)
                {
                    entity.IsAzureBlob = true;
                    entity.ContentFile = null;
                }
                else
                {
                    entity.IsAzureBlob = false;
                    entity.ContentFile = request.FileData;
                }

                var lstLogReferenceType = new List<string>
                {
                    Constant.IntegrationAttachmentReferenceType.UaucActionItem,
                    Constant.IntegrationAttachmentReferenceType.UaucReport,
                    Constant.IntegrationAttachmentReferenceType.UaucStopWork
                };

                if (!string.IsNullOrEmpty(request.ReferenceType) && lstLogReferenceType.Contains(request.ReferenceType))
                {
                    if (_signInManager.ListSelectedOpuIds != null && _signInManager.ListSelectedOpuIds.Any())
                    {
                        var uhseTenantId = _unitOfWork.MDEnterpriseRepository
                            .GetQuery(t => t.Id == _signInManager.ListSelectedOpuIds.FirstOrDefault())
                            .Select(t => t.UhseTenantId).FirstOrDefault();

                        if (uhseTenantId != Guid.Empty)
                        {
                            //add job
                            IntegrationHelper.InsertIntegrationJob(_unitOfWork, _signInManager.CurrentUserId,
                                Constant.TableName.Attachment, entity.Id);
                        }
                    }
                }


                _storageUnitOfWork.AttachmentRepository.Add(entity);

                await _storageUnitOfWork.SaveChangesAsync();

                return entity.Id;
            }
            catch (Exception ex)
            {
                await _logRequestService.Log(request, ex);
                throw ex;
            }
        }

        #endregion
    }
}