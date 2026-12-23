namespace Petronas.Domain.Commands
{
    public class GetUAUCByLevelCommand : InsightDashboardBaseCommand
    {
        public int PageSize { get; set; } = 4;
    }
}
