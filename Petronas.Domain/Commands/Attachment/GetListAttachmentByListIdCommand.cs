using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class GetListAttachmentByListIdCommand : ICommand
    {
        public Guid[] ListAttachmentId { get; set; }
        public int PageNumber { get; set; } = 0;
        public int PageSize { get; set; } = 10;
    }
}
