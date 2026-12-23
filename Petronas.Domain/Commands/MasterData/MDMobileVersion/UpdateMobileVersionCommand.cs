using System;

namespace Petronas.Domain.Commands.MasterData.MDMobileVersion
{
    public class UpdateMobileVersionCommand
    {
        public Guid Id { get; set; }
        public string Version { get; set; }
        public string Type { get; set; }
    }
}
