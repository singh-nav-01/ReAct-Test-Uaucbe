using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDLocation;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.Common;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDLocationService : BaseService, IMDLocationService
    {
        public MDLocationService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<MdLocationViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MdLocationViewModel>(request);
        }
        public Task<bool> ChangeOrder(ChangeOrderMdLocationCommand request)
        {
            return commandProcessor.ProcessAsync<ChangeOrderMdLocationCommand, bool>(request);
        }

        public Task<PaginatedResult<MdLocationViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MdLocationViewModel>>(request);
        }
        public Task<IEnumerable<KeyValueViewModel>> SearchAsyncByType(SearchMDLocationByTypeCommand request)
        {
            return commandProcessor.ProcessAsync<SearchMDLocationByTypeCommand, IEnumerable<KeyValueViewModel>>(request);
        }

        public Task<LocationMinimumTreeNodeViewModel> GetLocationTreeAsyncByEnterprise(GetLocationTreeByEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationTreeByEnterpriseCommand, LocationMinimumTreeNodeViewModel>(request);
        }

        public Task<LocationMinimumTreeNodeViewModel> GetLocationPdtTreeAsyncByEnterprise(GetLocationPdtTreeByEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationPdtTreeByEnterpriseCommand, LocationMinimumTreeNodeViewModel>(request);
        }

        public Task<LocationMinimumTreeNodeWithEndorserViewModel> GetLocationTreeWithEndorserByEnterprise(GetLocationTreeByEnterpriseCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationTreeByEnterpriseCommand, LocationMinimumTreeNodeWithEndorserViewModel>(request);
        }

        public Task<TreeNodeViewModel> GetLocationTreeAsyncByEnterpriseForUAUC(GetLocationTreeByEnterpriseForUaucCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationTreeByEnterpriseForUaucCommand, TreeNodeViewModel>(request);
        }

        public Task<TreeNodeViewModel> GetLocationTreeAsyncByEnterpriseAndRecordId(GetLocationTreeByEnterpriseAndRecordIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetLocationTreeByEnterpriseAndRecordIdCommand, TreeNodeViewModel>(request);
        }

        public Task<bool> CreateUpdateAsync(CreateUpdateMDLocationCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateMDLocationCommand, bool>(request);
        }

        public Task<bool> LocationDateTimeJobAsync(LocationDateTimeJobCommand request)
        {
            return commandProcessor.ProcessAsync<LocationDateTimeJobCommand, bool>(request);
        }
    }
}
