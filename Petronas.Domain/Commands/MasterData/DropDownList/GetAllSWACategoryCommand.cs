using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.DropDownList
{
    public class GetAllSwaCategoryCommand : ICommand
    {
        public Guid? UAUCReportId { get; set; }

        public string HazardClassification { get; set; }
    }
}
