using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetAllActivityCommand : ICommand
    {
        public Guid? UAUCReportId { get; set; }
    }
}
