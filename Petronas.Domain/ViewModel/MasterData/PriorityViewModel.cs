using System;

namespace Petronas.Domain.ViewModel.MasterData
{
    public class PriorityViewModel
    {
        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int Duration { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string DurationCategory { get; set; }

        public DateTime? DueDate { get; set; }

        #endregion
    }
}