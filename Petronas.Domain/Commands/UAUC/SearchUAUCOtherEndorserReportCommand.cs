using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class SearchUAUCOtherEndorserReportCommand : SearchCommand
    {
        public Guid? UAUCReportId { get; set; }
    }

}