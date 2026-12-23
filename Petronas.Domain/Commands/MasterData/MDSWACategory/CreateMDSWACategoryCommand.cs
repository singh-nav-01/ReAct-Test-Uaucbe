using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.MDSWACategory
{
    public class CreateMDSwaCategoryCommand : ICommand
    {
        #region Properties

        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

        public string Type { get; set; }

        public string Color { get; set; }

        #endregion
    }
}