using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class GetLastestAttachmentByReferenceIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
