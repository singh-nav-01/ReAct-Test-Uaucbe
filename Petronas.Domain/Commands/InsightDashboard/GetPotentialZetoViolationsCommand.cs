namespace Petronas.Domain.Commands
{
    public class GetPotentialZetoViolationsCommand : InsightDashboardBaseCommand
    {
        public int? Top { get; set; }
    }
}
