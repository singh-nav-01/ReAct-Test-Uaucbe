using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class DeleteAttachmentCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
