using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class CreateMDFiveStarRatingCommand : ICommand
    {
        public string Name { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }
        public Guid TenantId { get; set; }
    }
}
