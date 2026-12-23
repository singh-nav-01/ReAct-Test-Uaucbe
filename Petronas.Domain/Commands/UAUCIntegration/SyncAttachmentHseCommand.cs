using Petronas.Core.Command;

namespace Petronas.Domain.Commands.UAUCIntegration
{
    public class SyncAttachmentHseCommand : ICommand
    {
        public bool IsFirstTime { get; set; }
    }
}
