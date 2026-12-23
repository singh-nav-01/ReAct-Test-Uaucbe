using Petronas.Core.Command;

namespace Petronas.Domain.Commands.Workflow.CommonData
{
    public class ListCustomImplementationCommand : ICommand
    {
        public string Keyword { get; set; }
    }
}
