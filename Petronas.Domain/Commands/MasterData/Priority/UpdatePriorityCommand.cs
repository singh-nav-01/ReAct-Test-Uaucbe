using System;

namespace Petronas.Domain.Commands.MasterData.Priority
{
    public class UpdatePriorityCommand
    {
        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int Duration { get; set; }

        public string DurationCategory { get; set; }

        #endregion
    }
}