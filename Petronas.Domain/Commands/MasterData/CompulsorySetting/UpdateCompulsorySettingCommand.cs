using Petronas.Core.Command;
using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.CompulsorySetting
{
    public class UpdateCompulsorySettingCommand : ICommand
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public List<string> Type { get; set; }
        public bool IsCompulsory { get; set; }
    }
}
