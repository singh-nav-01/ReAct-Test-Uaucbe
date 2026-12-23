using System;

namespace Petronas.Domain.Commands.MasterData.MDCheckList
{
    public class SearchChildCheckListCommand : SearchCommand
    {
        public Guid Id { get; set; }
    }
}
