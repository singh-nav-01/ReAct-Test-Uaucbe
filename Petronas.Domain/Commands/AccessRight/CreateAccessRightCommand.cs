using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.AccessRight
{
    public class CreateMDAccessRightCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public int Sequence { get; set; }
        public string Category { get; set; }
        public bool IsActive { get; set; }
    }
}
