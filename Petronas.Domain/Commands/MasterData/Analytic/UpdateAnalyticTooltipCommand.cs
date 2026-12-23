using System;

namespace Petronas.Domain.Commands
{
    public class UpdateAnalyticTooltipCommand : CreateAnalyticTooltipCommand
    {
        public Guid Id { get; set; }
    }
}
