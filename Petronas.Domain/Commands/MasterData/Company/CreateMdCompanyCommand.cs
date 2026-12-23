
using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData
{
    public class CreateMdCompanyCommand : ICommand
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Oid { get; set; }
    }
}
