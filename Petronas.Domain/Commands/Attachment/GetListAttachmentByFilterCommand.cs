using System;

namespace Petronas.Domain.Commands.Attachment
{
    public class GetListAttachmentByFilterCommand : SearchCommand
    {
        public Guid? ReferenceId { get; set; }
        public string AttachmentType { get; set; }
        public string AttachmentName { get; set; }
        public string ReferenceType { get; set; }
    }
}