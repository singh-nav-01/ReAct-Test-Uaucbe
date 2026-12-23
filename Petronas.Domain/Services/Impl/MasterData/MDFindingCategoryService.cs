using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.MasterData.MDFindingCategory;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDFindingCategoryService : BaseService, IMDFindingCategoryService
    {
        #region Methods

        public MDFindingCategoryService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDFindingCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDFindingCategoryCommand, bool>(request);
        }

        public Task<MDFindingCategoryViewModel> GetAsync(GetFindingCategoryByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetFindingCategoryByIdCommand, MDFindingCategoryViewModel>(request);
        }

        public Task<PaginatedResult<MDFindingCategoryViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDFindingCategoryViewModel>>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDFindingCategoryCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDFindingCategoryCommand, bool>(request);
        }

        #endregion
    }
}