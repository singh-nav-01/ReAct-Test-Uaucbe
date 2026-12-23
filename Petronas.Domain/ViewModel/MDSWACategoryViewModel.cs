using System;

namespace Petronas.Domain.ViewModel
{
    public class MdswaCategoryViewModel
    {
        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string Type { get; set; }

        public string ColorCode { get; set; }

        public bool IsActive { get; set; }

        public DateTime InsertedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        #endregion
    }
}