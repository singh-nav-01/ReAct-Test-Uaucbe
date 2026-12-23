using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class CreateAnalyticTooltipCommand : ICommand
    {
        public string Code { get; set; }
        public string TitleInternal { get; set; }
        public string Description { get; set; }
    }
}
