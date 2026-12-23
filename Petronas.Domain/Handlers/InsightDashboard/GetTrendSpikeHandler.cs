using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetTrendSpikeHandler : BaseInsightDashboardHandler, ICommandHandler<GetTrendSpikeCommand, List<TrendSpikeViewModel>>
    {
        public GetTrendSpikeHandler(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager) :
              base(unitOfWork, signInManager)
        {
        }

        public async Task<List<TrendSpikeViewModel>> ExecuteAsync(GetTrendSpikeCommand request)
        {
            #region Fake Data

            var result = new List<TrendSpikeViewModel>
            {
                new TrendSpikeViewModel
                {
                    Name = "Not wearing ppe",
                    Date = DateTime.UtcNow.AddDays(2),
                    LocationName = "ANSI",
                    Percent = 12,
                },
                new TrendSpikeViewModel
                {
                    Name = "Not wearing ppe",
                    Date = DateTime.UtcNow.AddDays(1),
                    LocationName = "ANSI",
                    Percent = 32,
                },
                new TrendSpikeViewModel
                {
                    Name = "Not wearing ppe",
                    LocationName = "ANSI",
                    Date = DateTime.UtcNow,
                    Percent = 42,
                },
            };

            #endregion

            return result;
        }
    }
}
