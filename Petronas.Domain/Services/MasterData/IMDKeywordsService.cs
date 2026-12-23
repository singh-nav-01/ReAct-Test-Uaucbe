using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.BatchUpload;
using Petronas.Domain.Commands.MasterData.Keywords;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.MasterData
{
    public interface IMDKeywordsService
    {
        Task<bool> CreateAsync(CreateMDKeywordsCommand request);
        Task<bool> UpdateAsync(UpdateMDKeywordsCommand request);
        Task<MDKeywordsViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<MDKeywordsViewModel>> SearchAsync(SearchCommand request);
        Task<bool> ImportingReadAsync(ImportingReadCommand command);
        Task<List<MDKeywordsViewModel>> GetAllMdKeywordAsync(SearchMdKeywordCommand request);
    }
}
