using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class DeleteAnalyticTooltipHandler : BaseHandler, ICommandHandler<DeleteAnalyticTooltipCommand, bool>
    {
        public DeleteAnalyticTooltipHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteAnalyticTooltipCommand request)
        {
            unitOfWork.AnalyticTooltipRepository.Delete(x => x.Id == request.Id, true);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
