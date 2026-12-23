using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class SearchOtherObserverCommand : SearchCommand
    {
        public Guid? UaucReportId { get; set; }
    }
}
