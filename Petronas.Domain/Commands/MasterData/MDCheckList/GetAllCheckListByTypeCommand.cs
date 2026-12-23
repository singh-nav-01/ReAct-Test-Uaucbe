using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDCheckList
{
    public class GetAllCheckListByTypeCommand : ICommand
    {
        public string Type { get; set; }

        public Guid? UAUCReportId { get; set; }
    }
}
