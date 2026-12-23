using Petronas.Core.Command;

namespace Petronas.Domain.Commands.MasterData.Priority
{
    public class CreatePriorityCommand : ICommand
    {
        /// <summary>
        /// Priority name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Priority description
        /// </summary>
        public string Description { get; set; }

        public bool IsActive { get; set; }

        public string DurationCategory { get; set; }

        public int Duration { get; set; }
    }
}