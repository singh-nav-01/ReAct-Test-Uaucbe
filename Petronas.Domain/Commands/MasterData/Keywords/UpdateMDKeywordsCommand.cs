using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.Keywords
{
    public class UpdateMDKeywordsCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsEdit { get; set; }
        public bool IsActive { get; set; }
        public List<KeywordMappingCommand> ListKeywordMapping { get; set; }
    }
}
