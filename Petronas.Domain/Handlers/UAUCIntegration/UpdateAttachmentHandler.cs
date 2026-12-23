using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public class UpdateAttachmentHandler : ICommandHandler<AttachmentIntegrationModel, bool>
    {
        #region Properties

        private readonly IStorageUnitOfWork _storageUnitOfWork;
        private readonly IPetronasUnitOfWork _unitOfWork;

        #endregion

        #region Constructor

        public UpdateAttachmentHandler(IStorageUnitOfWork storageUnitOfWork, IPetronasUnitOfWork unitOfWork)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Methods

        public async Task<bool> ExecuteAsync(AttachmentIntegrationModel request)
        {
            try
            {
                var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
                var inserter = await _unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
                if (inserter == null)
                {
                    inserter = await _unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
                }

                var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
                var updater = await _unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();

                if (updater == null)
                {
                    updater = await _unitOfWork.UserRepository.GetQuery()
                        .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
                }


                if (request.RecordAction == Constant.IntegrationRecordAction.Update)
                {
                    var entity = await _storageUnitOfWork.AttachmentRepository.GetByIdAsync(request.Id);
                    if (entity != null)
                    {
                        _storageUnitOfWork.AttachmentRepository.Delete(entity);
                    }
                }
                else
                {
                    var attachmentId = Guid.NewGuid();
                    var isUploadBlob = await BlobStorageHelper.CreateStorageBlobAsync(request.ReferenceId, attachmentId, Convert.FromBase64String(request.FileContentBase64));

                    var entity = new StorageAttachment
                    {
                        Id = attachmentId,
                        AttachmentType = Constant.AttachmentType.DOCUMENT,
                        DocumentName = request.FileName,
                        DocumentType = GetDocumentType(request.FileExtension),
                        FileName = request.FileName,
                        //ContentFile = Convert.FromBase64String(request.FileContentBase64),
                        Extension = request.FileExtension,
                        Mime = GetFileType(request.FileExtension),
                        ReferenceId = request.ReferenceId,
                        //IsDeleTable = request.IsDeletable,
                        ReferenceType = request.ReferenceType,
                        InsertedAt = request.InsertedAt,
                        InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                        UpdatedAt = request.UpdatedAt,
                        UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty,
                        IsAzureBlob = true
                    };

                    if (isUploadBlob)
                    {
                        entity.IsAzureBlob = true;
                        entity.ContentFile = null;
                    }
                    else
                    {
                        entity.IsAzureBlob = false;
                        entity.ContentFile = Convert.FromBase64String(request.FileContentBase64);
                    }

                    _storageUnitOfWork.AttachmentRepository.Add(entity);
                    await _storageUnitOfWork.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string GetFileType(string extension)
        {
            switch (extension)
            {
                case ".doc":
                    return "application/msword";
                case ".docx":
                    return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case ".xlsx":
                    return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case ".txt":
                    return "text/plain";
                case ".pdf":
                    return "application/pdf";
                case ".JPEG":
                    return "image/jpeg";
                case ".jpg":
                    return "image/jpeg";
                case ".JPG":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".PNG":
                    return "image/jpeg";
                case ".rtf":
                    return "application/rtf";
                case ".pptx":
                    return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case ".zip":
                    return "application/x-zip-compressed";
                default:
                    return "application/octet-stream";
            }
        }

        public static string GetDocumentType(string extension)
        {
            switch (extension)
            {
                case ".doc":
                    return "Others";
                case ".docx":
                    return "Others";
                case ".xlsx":
                    return "Others";
                case ".txt":
                    return "Others";
                case ".pdf":
                    return "Others";
                case ".JPEG":
                    return "Image";
                case ".jpg":
                    return "Image";
                case ".JPG":
                    return "Image";
                case ".png":
                    return "Image";
                case ".PNG":
                    return "Image";
                case ".rtf":
                    return "Others";
                case ".pptx":
                    return "Others";
                case ".zip":
                    return "Others";
                default:
                    return "Others";
            }
        }

        #endregion
    }
}
