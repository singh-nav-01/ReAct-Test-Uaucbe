using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDSWACategory;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDSwaCategoryService : BaseService, IMdswaCategoryService
    {
        #region Methods

        public MDSwaCategoryService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDSwaCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDSwaCategoryCommand, bool>(request);
        }

        public Task<MdswaCategoryViewModel> GetAsync(GetSwaCategoryByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetSwaCategoryByIdCommand, MdswaCategoryViewModel>(request);
        }

        public Task<PaginatedResult<MdswaCategoryViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MdswaCategoryViewModel>>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDSwaCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDSwaCategoryCommand, bool>(request);
        }

        #endregion
    }
}