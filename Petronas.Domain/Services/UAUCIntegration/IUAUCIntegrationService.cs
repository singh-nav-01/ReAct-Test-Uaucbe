using IP.Products.Model.UAUCIntegration;
using Petronas.Domain.Commands.UAUCIntegration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.UAUCIntegration
{
    public interface IUaucIntegrationService
    {
        Task<List<IntegrationResponseModel>> SynDataFromHSE(UAUCIntegrationModel request);
        Task<bool> SynAttachmentHse(SyncAttachmentHseCommand command);
        Task<bool> AttachmentUpdate(AttachmentIntegrationModel request);
        Task<List<Guid>> EnterpriseGetUhseTenantList(EnterpriseGetUhseTenantListCommand request);
        Task<bool> SyncDataToUhse(SyncDataToUhseCommand request);
    }
}
