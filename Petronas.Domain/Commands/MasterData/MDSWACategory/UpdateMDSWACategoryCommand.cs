using System;

namespace Petronas.Domain.Commands.MasterData.MDSWACategory
{
    public class UpdateMDSwaCategoryCommand
    {
        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Type { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public string Color { get; set; }

        #endregion
    }
}