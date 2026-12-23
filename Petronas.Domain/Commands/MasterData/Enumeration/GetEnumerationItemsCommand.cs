using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.Enumeration
{
    public class GetEnumerationItemsCommand : ICommand
    {
        public Guid? EnumerationId { get; set; }
        public string EnumerationName { get; set; }
        public bool IncludeInactive { get; set; }
    }
}
