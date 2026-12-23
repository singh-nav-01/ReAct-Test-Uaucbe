using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDFindingCategory
{
    public class CreateMDFindingCategoryCommand : ICommand
    {
        #region Properties

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public bool RequireLeastOneActionItem { get; set; }

        public bool ForOtherModules { get; set; }

        public bool ForUaUc { get; set; }

        #endregion
    }
}