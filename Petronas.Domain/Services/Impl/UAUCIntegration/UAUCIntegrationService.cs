using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Domain.Commands.UAUCIntegration;
using Petronas.Domain.Services.UAUCIntegration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.UAUCIntegration
{
    public class UaucIntegrationService : BaseService, IUaucIntegrationService
    {
        public UaucIntegrationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<List<IntegrationResponseModel>> SynDataFromHSE(UAUCIntegrationModel request)
        {
            return commandProcessor.ProcessAsync<UAUCIntegrationModel, List<IntegrationResponseModel>>(request);
        }

        public Task<bool> SynAttachmentHse(SyncAttachmentHseCommand command)
        {
            return commandProcessor.ProcessAsync<SyncAttachmentHseCommand, bool>(command);
        }
        public Task<bool> AttachmentUpdate(AttachmentIntegrationModel request)
        {
            return commandProcessor.ProcessAsync<AttachmentIntegrationModel, bool>(request);
        }

        public Task<List<Guid>> EnterpriseGetUhseTenantList(EnterpriseGetUhseTenantListCommand request)
        {
            return commandProcessor.ProcessAsync<EnterpriseGetUhseTenantListCommand, List<Guid>>(request);
        }

        public Task<bool> SyncDataToUhse(SyncDataToUhseCommand request)
        {
            return commandProcessor.ProcessAsync<SyncDataToUhseCommand, bool>(request);
        }
    }
}
