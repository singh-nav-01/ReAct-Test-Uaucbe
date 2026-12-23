using Petronas.Core.Command;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.CompulsorySetting
{
    public class CreateCompulsorySettingCommand : ICommand
    {
        public string Name { get; set; }
        public List<string> Type { get; set; }
        public bool IsCompulsory { get; set; }
    }
}
