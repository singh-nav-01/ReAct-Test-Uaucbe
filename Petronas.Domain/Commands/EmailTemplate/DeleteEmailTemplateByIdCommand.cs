using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.EmailTemplate
{
    public class DeleteEmailTemplateByIdCommand : ICommand
    {
        public Guid Id { get; set; }
    }
}
