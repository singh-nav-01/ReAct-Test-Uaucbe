using System;

namespace Petronas.Domain.Commands.MasterData.MDFindingCategory
{
    public class UpdateMDFindingCategoryCommand
    {
        #region Properties

        #region Properties

        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool RequireLeastOneActionItem { get; set; }

        public bool ForOtherModules { get; set; }

        public bool? ForUAUC { get; set; }

        #endregion

        #endregion
    }
}