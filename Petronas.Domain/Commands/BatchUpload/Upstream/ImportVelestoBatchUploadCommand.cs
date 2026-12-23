using System;

namespace Petronas.Domain.Commands.BatchUpload.Upstream
{
    public class ImportVelestoBatchUploadCommand : ImportBatchUploadCommand
    {
        public Guid ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string LocationName { get; set; }
        public Guid LocationId { get; set; }
        public string ExactLocation { get; set; }
        public string EndorserAndResumptionEmail { get; set; }
    }
}
