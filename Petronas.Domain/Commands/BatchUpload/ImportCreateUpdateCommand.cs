using Petronas.Core.Command;
using Petronas.Domain.Models;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class ImportCreateUpdateCommand : ICommand
    {
        public List<ImportItem> LstImport { get; set; }
    }
}
