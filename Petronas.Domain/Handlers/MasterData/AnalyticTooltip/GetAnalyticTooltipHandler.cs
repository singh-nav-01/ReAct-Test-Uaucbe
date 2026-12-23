using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetAnalyticTooltipHandler : BaseHandler, ICommandHandler<GetByIdCommand, AnalyticTooltipViewModel>
    {
        public GetAnalyticTooltipHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
        }

        public async Task<AnalyticTooltipViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.AnalyticTooltipRepository.GetQuery(s => s.Id == request.Id)
                .Select(m => new AnalyticTooltipViewModel
                {
                    Id = m.Id,
                    Code = m.Code,
                    TitleInternal = m.Title,
                    Description = m.Description
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
