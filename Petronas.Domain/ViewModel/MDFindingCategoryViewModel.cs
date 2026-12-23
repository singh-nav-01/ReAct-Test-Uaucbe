using System;

namespace Petronas.Domain.ViewModel
{
    public class MDFindingCategoryViewModel
    {
        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public int Sequence { get; set; }

        public DateTime InsertedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public bool RequireLeastOneActionItem { get; set; }

        public bool ForOtherModules { get; set; }

        public bool? ForUAUC { get; set; }

        #endregion
    }
}