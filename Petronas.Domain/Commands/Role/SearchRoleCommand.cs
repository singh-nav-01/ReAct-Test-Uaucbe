using Petronas.Core.Command;

namespace Petronas.Domain.Commands.Role
{
    public class SearchRoleCommand : ICommand
    {
        public string Keyword { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public bool IncludeInactive { get; set; }
    }
}
