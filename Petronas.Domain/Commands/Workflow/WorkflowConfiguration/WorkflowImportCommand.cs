using Petronas.Core.Command;
using System.IO;

namespace Petronas.Domain.Commands.Workflow.WorkflowConfiguration
{
    public class WorkflowImportCommand : ICommand
    {
        public MemoryStream ExcelFileStream { get; set; }
    }
}