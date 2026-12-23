using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.Keywords;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Keywords
{
    public class GetAllMdKeywordHandler : BaseHandler, ICommandHandler<SearchMdKeywordCommand, List<MDKeywordsViewModel>>
    {
        public GetAllMdKeywordHandler(IPetronasUnitOfWork unitOfWork) :
                base(unitOfWork)
        {

        }

        public async Task<List<MDKeywordsViewModel>> ExecuteAsync(SearchMdKeywordCommand request)
        {
            var results = await unitOfWork.MDKeywordRepository.GetQuery()
                .Select(s => new MDKeywordsViewModel
                {
                    Id = s.Id,
                    Name = s.Name,
                    Type = s.Type,
                    IsActive = s.IsActive,
                    ListKeywordMapping = s.MDKeywordMappings
                                     .Select(x => new MDKeywordMappingViewModel
                                     {
                                         Id = x.Id,
                                         Name = x.Name,
                                         IsActive = x.IsActive,
                                     }).ToList()
                })
                .ToListAsync();

            return results;
        }
    }
}
