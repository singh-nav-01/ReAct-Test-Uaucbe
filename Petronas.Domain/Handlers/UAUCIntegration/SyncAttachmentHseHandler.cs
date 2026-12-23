using Autofac;
using IP.Products.Model.UAUCIntegration;
using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.UAUCIntegration;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncAttachmentHseHandler : ICommandHandler<SyncAttachmentHseCommand, bool>
    {
        #region Properties

        private readonly IApplicationSignInManager _signInManager;
        private readonly PetronasUserManager _userManager;
        private readonly PetronasRoleManager _roleManager;
        private readonly IComponentContext _componentContext;

        private readonly IStorageUnitOfWork _storageUnitOfWork;

        private readonly IPetronasUnitOfWork _unitOfWork;

        private List<SchedulerJob> ListUaucSchedulerJobs;

        public string HseApiUrl => ConfigurationManager.AppSettings[Constant.Configuration.HseRootUrl] + "/api/UAUCIntegrationJob/";

        #endregion

        #region Constructors

        public SyncAttachmentHseHandler(IPetronasUnitOfWork unitOfWork, IStorageUnitOfWork storageUnitOfWork,
            IApplicationSignInManager signInManager, PetronasUserManager userManager,
            IComponentContext componentContext, PetronasRoleManager roleManager)
        {
            _storageUnitOfWork = storageUnitOfWork;
            _unitOfWork = unitOfWork;
            _signInManager = signInManager;
            _componentContext = componentContext;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        #endregion


        public async Task<bool> ExecuteAsync(SyncAttachmentHseCommand request)
        {
            LoggerHelper.WriteLog("Start sync attachment from UAUC");

            var users = _unitOfWork.UserRepository.GetQuery();
            var lstIntegrations = await _unitOfWork.SchedulerJobRepository.GetQuery().Where(
                    t => t.Status == Constant.UAUCSchedulerJobStatus.Init &&
                         t.RecordType == Constant.TableName.Attachment).Take(3)
                .ToListAsync();

            var recordIds = lstIntegrations.Select(t => t.RecordId).ToList();

            var lstAttachments = await _storageUnitOfWork.AttachmentRepository.GetQuery().Where(t => recordIds.Contains(t.Id))
                .ToListAsync();

            var url = ConfigurationManager.AppSettings.Get(Constant.SchedulerJobConstants
                          .SchedulerApplicationRoot) + "UpdateAttachment";

            LoggerHelper.WriteLog($"Url to sync: {url}");

            foreach (var integration in lstIntegrations.OrderBy(t => t.InsertedAt))
            {
                LoggerHelper.WriteLog($"Attachment Id: {integration.RecordId}");

                var attachment = lstAttachments.FirstOrDefault(t => t.Id == integration.RecordId);

                if (attachment != null && attachment.ReferenceId.HasValue)
                {
                    var attachmentModel = new AttachmentIntegrationModel
                    {
                        FileName = attachment.FileName,
                        FileExtension = attachment.Extension,
                        FileDisplayName = attachment.FileName,
                        ReferenceId = attachment.ReferenceId.Value,
                        ReferenceType = attachment.ReferenceType,
                        FileContentBase64 = attachment.ContentFile == null ? string.Empty : Convert.ToBase64String(attachment.ContentFile)
                    };

                    if (string.IsNullOrEmpty(attachmentModel.FileContentBase64))
                    {
                        var data = BlobStorageHelper.GetItemFromAzureStorage(attachment.ReferenceId, attachment.Id);

                        LoggerHelper.WriteLog($"Data size: {data.Length}");

                        attachmentModel.FileContentBase64 = Convert.ToBase64String(data);
                    }

                    //LoggerHelper.WriteLog($"Attachment Content Base: {attachmentModel.FileContentBase64}");

                    attachmentModel.InsertedByName = users.FirstOrDefault(c => c.Id == attachment.InsertedById)?.UserName;
                    attachmentModel.UpdatedByName = attachmentModel.InsertedByName;

                    LoggerHelper.WriteLog($"Inserted By: {attachmentModel.InsertedByName}");

                    attachmentModel.TenantId = GetTenantFromReferenceId(attachment.ReferenceType, attachment.ReferenceId.Value);
                    LoggerHelper.WriteLog($"TenantId: {attachmentModel.TenantId}");
                    attachmentModel.RecordAction = integration.RecordAction;

                    //TODO: Query user database and get related user information

                    var parameters = JsonConvert.SerializeObject(attachmentModel);
                    var result = ApiHelper.Post(url, parameters);

                    LoggerHelper.WriteLog($"Result from UHSE: {JsonConvert.SerializeObject(result)}");

                    if (result.IsSuccessStatusCode)
                    {
                        integration.Status = Constant.UAUCSchedulerJobStatus.Completed;
                        _unitOfWork.SchedulerJobRepository.Update(integration);
                        continue;
                    }
                }

                integration.Status = Constant.UAUCSchedulerJobStatus.Failed;
                _unitOfWork.SchedulerJobRepository.Update(integration);
            }

            await _unitOfWork.SaveChangesAsync();

            return true;
        }

        public Guid GetTenantFromReferenceId(string referenceType, Guid referenceId)
        {
            var tenantId = Guid.Empty;
            if (referenceType == "StopWork" || referenceType == "iP.Products.Models.UAUC.Entities.UAUCReport")
            {
                var uauc = _unitOfWork.UAUCReportRepository.GetQuery().FirstOrDefault(c => c.Id == referenceId);
                if (uauc != null)
                {
                    var enterprise = _unitOfWork.MDEnterpriseRepository.GetQuery().Where(c => c.Id == uauc.MDEnterpriseId).FirstOrDefault();
                    tenantId = enterprise.UhseTenantId;
                }
            }
            else
            {
                var actionitem = _unitOfWork.ActionItemRepository.GetQuery().FirstOrDefault(c => c.Id == referenceId);
                if (actionitem != null)
                {
                    var enterprise = _unitOfWork.MDEnterpriseRepository.GetQuery().FirstOrDefault(c => c.Id == actionitem.MDEnterpriseId);
                    tenantId = enterprise.UhseTenantId;
                }
            }

            return tenantId;
        }
    }
}
