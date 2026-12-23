using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UpdateAnalyticTooltipHandler : BaseHandler, ICommandHandler<UpdateAnalyticTooltipCommand, bool>
    {
        public UpdateAnalyticTooltipHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateAnalyticTooltipCommand request)
        {
            var isDuplicate = unitOfWork.AnalyticTooltipRepository
                .GetQuery(x => x.Id != request.Id
                    && x.Title.ToLower() == request.TitleInternal.ToLower()
                    && x.Code == request.Code)
                .Any();

            if (isDuplicate)
                throw new ArgumentException(Constant.ErrorFromServer + "Another Tooltip with same title and code has already existed");

            var analyticTooltipEntity = unitOfWork.AnalyticTooltipRepository
                .GetQuery(x => x.Id == request.Id)
                .FirstOrDefault();

            if (analyticTooltipEntity == null)
                throw new ArgumentException(Constant.ErrorFromServer + "This tooltip does not exist");

            analyticTooltipEntity.Code = request.Code;
            analyticTooltipEntity.Title = request.TitleInternal;
            analyticTooltipEntity.Description = request.Description;

            unitOfWork.AnalyticTooltipRepository.Update(analyticTooltipEntity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
