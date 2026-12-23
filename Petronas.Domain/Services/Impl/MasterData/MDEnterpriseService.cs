using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDEnterpriseService : BaseService, IMDEnterpriseService
    {
        public MDEnterpriseService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDEnterpriseCommand, bool>(request);
        }

        public Task<MDEnterpriseViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDEnterpriseViewModel>(request);
        }

        public Task<MDListEnterpriseIdViewModel> GetListEnterpriseByName(GetListEnterpriseByNameCommand request)
        {
            return commandProcessor.ProcessAsync<GetListEnterpriseByNameCommand, MDListEnterpriseIdViewModel>(request);
        }

        public Task<PaginatedResult<MDEnterpriseViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDEnterpriseViewModel>>(request);
        }
        public Task<TreeNodeViewModel> GetEnterpriseTreeByEnterpriseId(GetMdEnterpriseTreeByEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetMdEnterpriseTreeByEnterpriseCommand, TreeNodeViewModel>(request);
        }

        public Task<TreeNodeViewModel> GetEnterpriseTreeForCurrentUser(GetMdEnterpriseTreeForCurrentUserCommand request)
        {
            return commandProcessor.ProcessAsync<GetMdEnterpriseTreeForCurrentUserCommand, TreeNodeViewModel>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDEnterpriseCommand, bool>(request);
        }

        public Task<bool> SyncEnterprise(List<MdEnterpriseSyncCommand> request)
        {
            return commandProcessor.ProcessAsync<List<MdEnterpriseSyncCommand>, bool>(request);
        }

        public Task<bool> EnterpriseSubscriptionAsync(EventGridEnterpriseSubscriptionCommand request)
        {
            return commandProcessor.ProcessAsync<EventGridEnterpriseSubscriptionCommand, bool>(request);
        }

        public Task<bool> EnterpriseIntegrationAsync(EnterpriseIntegrationCommand request)
        {
            return commandProcessor.ProcessAsync<EnterpriseIntegrationCommand, bool>(request);
        }

        public Task<List<KeyValueViewModel>> GetListEnterpriseChildrenByParentName(GetListEnterpriseChildrenByParentNameCommand request)
        {
            return commandProcessor.ProcessAsync<GetListEnterpriseChildrenByParentNameCommand, List<KeyValueViewModel>>(request);
        }

        public Task<List<KeyValueViewModel>> GetListEnterpriseChildrenByParentId(GetListEnterpriseChildrenByParentIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetListEnterpriseChildrenByParentIdCommand, List<KeyValueViewModel>>(request);
        }

        public Task<bool> UpdateEnterpriseByTypeMenuAsync(UpdateMDEnterpriseByTypeMenuCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDEnterpriseByTypeMenuCommand, bool>(request);
        }

        public Task<List<KeyValueViewModel>> GetListEnterpriseByTypeMenuAsync(GetListEnterpriseByTypeMenuCommand request)
        {
            return commandProcessor.ProcessAsync<GetListEnterpriseByTypeMenuCommand, List<KeyValueViewModel>>(request);
        }
    }
}
