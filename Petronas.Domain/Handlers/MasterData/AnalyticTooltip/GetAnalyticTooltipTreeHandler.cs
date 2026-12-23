using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetAnalyticTooltipTreeHandler : BaseHandler, ICommandHandler<GetAnalyticTooltipTreeCommand, List<AnalyticTooltipViewModel>>
    {
        public GetAnalyticTooltipTreeHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<List<AnalyticTooltipViewModel>> ExecuteAsync(GetAnalyticTooltipTreeCommand request)
        {
            var query = unitOfWork.AnalyticTooltipRepository.GetQuery();
            var result = query.Where(p => !p.Code.Contains("."))
                .Select(p => new AnalyticTooltipViewModel
                {
                    Id = p.Id,
                    Code = p.Code,
                    TitleInternal = p.Title,
                    Description = p.Description,
                    Children = query.Where(c => c.Code.StartsWith(p.Code + "."))
                        .OrderBy(c => c.Code)
                        .Select(c => new AnalyticTooltipChildModel
                        {
                            Id = c.Id,
                            Code = c.Code,
                            TitleInternal = c.Title,
                            Description = c.Description,
                        })
                })
                .ToList();

            return result;
        }
    }
}
