using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class DownloadAttachmentCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
