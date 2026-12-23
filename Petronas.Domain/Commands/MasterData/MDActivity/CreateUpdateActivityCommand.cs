using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData.MDActivity
{
    public class CreateUpdateActivityCommand : ICommand
    {
        public Guid? Id { get; set; }
        public string Activity { get; set; }
        public string Description { get; set; }
        public bool? IsActive { get; set; }
    }
}
