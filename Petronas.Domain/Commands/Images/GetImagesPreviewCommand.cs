using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands
{
    public class GetImagesPreviewCommand : ICommand
    {
        public string TableName { get; set; }
        public Guid Id { get; set; }
        public string FieldName { get; set; }
    }
}