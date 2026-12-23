using System;

namespace Petronas.Domain.Commands
{
    public class GetIncidentsInPast6MonthsCommand : InsightDashboardSearchCommand
    {
        public GetIncidentsInPast6MonthsCommand()
        {
            From = DateTime.Today.AddMonths(-6);
        }

        public DateTime From { get; }
    }
}
