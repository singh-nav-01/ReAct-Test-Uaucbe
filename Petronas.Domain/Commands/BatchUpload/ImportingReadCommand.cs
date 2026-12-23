using DocumentFormat.OpenXml.Packaging;
using Petronas.Core.Command;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class ImportingReadCommand : ICommand
    {

        public ImportingReadCommand()
        {

        }

        public ImportingReadCommand(SpreadsheetDocument _fileImport, string uaucId)
        {
            fileImport = _fileImport;
        }

        public SpreadsheetDocument fileImport { get; set; }
    }
}
