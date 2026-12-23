using System;

namespace Petronas.Domain.Commands.IGA
{
    public class IgaGetUserRolesCommand : SearchCommand
    {
        public Guid UserId { get; set; }
    }
}
