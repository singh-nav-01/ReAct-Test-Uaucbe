namespace Petronas.Domain.Commands.StatisticDashboard
{
    public class GetSubmisstionByIndividualsCommand : StatisticDashboardBaseCommand
    {
        public int LimitReport { get; set; } = 30000;
    }
}
