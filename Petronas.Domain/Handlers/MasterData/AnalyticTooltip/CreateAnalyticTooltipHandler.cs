using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class CreateAnalyticTooltipHandler : BaseHandler, ICommandHandler<CreateAnalyticTooltipCommand, bool>
    {
        public CreateAnalyticTooltipHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(CreateAnalyticTooltipCommand request)
        {
            var isDuplicate = unitOfWork.AnalyticTooltipRepository.GetQuery(x => x.Code == request.Code && x.Title.ToLower() == request.TitleInternal.ToLower())
                .Any();
            if (isDuplicate)
                throw new ArgumentException(Constant.ErrorFromServer + "The Analytic tooltip's title has already existed within same code and title.");

            var analyticTooltipEntity = new AnalyticTooltip
            {
                Code = request.Code,
                Title = request.TitleInternal,
                Description = request.Description
            };

            unitOfWork.AnalyticTooltipRepository.Add(analyticTooltipEntity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
