using System;

namespace Petronas.Domain.Commands.MasterData
{
    public class UpdateMDFiveStarRatingCommand : CreateMDFiveStarRatingCommand
    {
        public Guid Id { get; set; }
    }
}
