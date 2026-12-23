using Petronas.Core.Command;

namespace Petronas.Domain.Commands
{
    public class BasicSearchCommand : ICommand
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string OrderBy { get; set; }
        public string OrderDirection { get; set; }
    }
}
