using Petronas.Core.Command;
using System;

namespace Petronas.Domain.Commands.EmailTemplate
{
    public class CreateUpdateEmailTemplateCommand : ICommand
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public bool IsActive { get; set; }
    }
}
