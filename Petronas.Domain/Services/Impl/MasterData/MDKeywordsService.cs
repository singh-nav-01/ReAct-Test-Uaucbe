using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.MasterData.Keywords;
using Petronas.Domain.Services.MasterData;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.MasterData
{
    public class MDKeywordsService : BaseService, IMDKeywordsService
    {
        public MDKeywordsService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<bool> CreateAsync(CreateMDKeywordsCommand request)
        {
            return commandProcessor.ProcessAsync<CreateMDKeywordsCommand, bool>(request);
        }

        public Task<bool> UpdateAsync(UpdateMDKeywordsCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateMDKeywordsCommand, bool>(request);
        }

        public Task<MDKeywordsViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, MDKeywordsViewModel>(request);
        }

        public Task<PaginatedResult<MDKeywordsViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<MDKeywordsViewModel>>(request);
        }

        public Task<bool> ImportingReadAsync(ImportingReadCommand command)
        {
            return commandProcessor.ProcessAsync<ImportingReadCommand, bool>(command);
        }

        public Task<List<MDKeywordsViewModel>> GetAllMdKeywordAsync(SearchMdKeywordCommand request)
        {
            return commandProcessor.ProcessAsync<SearchMdKeywordCommand, List<MDKeywordsViewModel>>(request);
        }
    }
}
