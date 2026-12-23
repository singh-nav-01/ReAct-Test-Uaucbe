using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.CompulsorySetting
{
    public class DeleteCompulsorySettingByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
