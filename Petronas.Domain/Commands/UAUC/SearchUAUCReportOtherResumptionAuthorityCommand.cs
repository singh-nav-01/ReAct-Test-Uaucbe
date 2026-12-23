using System;

namespace Petronas.Domain.Commands.UAUC
{
    public class SearchUAUCReportOtherResumptionAuthorityCommand : SearchCommand
    {
        public Guid? UAUCReportId { get; set; }
    }

}