using System;

namespace Petronas.Domain.Commands.MasterData.MDCheckList
{
    public class TriggerTypeLevelCheckListCommand : SearchCommand
    {
        public Guid Id { get; set; }
    }
}
