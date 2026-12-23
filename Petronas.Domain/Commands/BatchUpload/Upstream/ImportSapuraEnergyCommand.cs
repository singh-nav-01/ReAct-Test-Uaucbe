using DocumentFormat.OpenXml.Packaging;
using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class ImportSapuraEnergyCommand : ICommand
    {
        public ImportSapuraEnergyCommand()
        {

        }

        public ImportSapuraEnergyCommand(SpreadsheetDocument _fileImport, string uaucId)
        {
            fileImport = _fileImport;
        }

        public SpreadsheetDocument fileImport { get; set; }

        public Guid ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string LocationName { get; set; }
        public Guid LocationId { get; set; }
        public string ExactLocation { get; set; }
        public string EndorserAndResumptionEmail { get; set; }
    }
}
