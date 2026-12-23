using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.UAUC
{
    public class UAUCReportEndorseCommand : ICommand
    {
        public Guid RecordId { get; set; }
        public Guid? EndorserResumptionDepartmentId { get; set; }
        public string Remark { get; set; }
        public Guid CommandId { get; set; }
        public bool IsProcessSafety { get; set; }
        public bool? IsHighPotential { get; set; }
        public string InvestigationRootCause { get; set; }
        public List<InvestigationDetail> InvestigationDetail { get; set; }
        public Guid? TypeOfEmergencyResponseId { get; set; }
    }
}
