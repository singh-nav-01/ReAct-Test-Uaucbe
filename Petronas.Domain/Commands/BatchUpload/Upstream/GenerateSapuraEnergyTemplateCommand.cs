using Petronas.Core.Command;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.BatchUpload
{
    public class GenerateSapuraEnergyTemplateCommand : ICommand
    {
        public List<string> LocationIds { get; set; }
    }
}
