using Petronas.Core.Command;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.Keywords
{
    public class CreateMDKeywordsCommand : ICommand
    {
        public string Name { get; set; }
        public string Type { get; set; }
        public bool IsEdit { get; set; }
        public bool IsActive { get; set; }
        public List<KeywordMappingCommand> ListKeywordMapping { get; set; }
    }

    public class KeywordMappingCommand
    {
        public string Name { get; set; }
    }
}
