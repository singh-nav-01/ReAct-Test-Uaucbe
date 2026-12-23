using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData.Keywords;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
namespace Petronas.Domain.Handlers.MasterData.Keywords
{
    public class GetMdKeywordByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, MDKeywordsViewModel>
    {
        public GetMdKeywordByIdHandler(IPetronasUnitOfWork unitOfWork) :
              base(unitOfWork)
        {
        }

        public async Task<MDKeywordsViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.MDKeywordRepository.GetQuery(true)
                                 .Where(x => x.Id == request.Id)
                                 .Select(s => new MDKeywordsViewModel
                                 {
                                     Id = s.Id,
                                     IsActive = s.IsActive,
                                     UpdatedBy = s.UpdatedBy.DisplayName,
                                     UpdatedAt = s.UpdatedAt,
                                     Name = s.Name,
                                     Type = s.Type,
                                     ListKeywordMapping = s.MDKeywordMappings
                                                     .Select(x => new MDKeywordMappingViewModel
                                                     {
                                                         Id = x.Id,
                                                         Name = x.Name,
                                                         IsActive = x.IsActive,
                                                         UpdatedBy = x.UpdatedBy.DisplayName,
                                                         UpdatedAt = x.UpdatedAt,
                                                     }).ToList()
                                 })
                                 .FirstOrDefaultAsync();

            return result;
        }
    }
}
