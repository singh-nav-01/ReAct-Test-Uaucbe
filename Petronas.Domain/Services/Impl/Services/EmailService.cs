using Petronas.Core.Command;
using Petronas.Domain.Commands.Services;
using Petronas.Domain.Services.Services;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl.Services
{
    public class EmailService : BaseService, IEmailService
    {
        public EmailService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {

        }

        public Task<bool> EmailServiceForEndorserAsync(EmailServiceForEndorserCommand request)
        {
            return commandProcessor.ProcessAsync<EmailServiceForEndorserCommand, bool>(request);
        }

        public Task<bool> EmailServiceNearRepeatAndDuplicateAsync(EmailServiceNearRepeatToEndorserCommand request)
        {
            return commandProcessor.ProcessAsync<EmailServiceNearRepeatToEndorserCommand, bool>(request);
        }

        public Task<bool> EmailServiceNotificationPotentialZetoViolations(EmailNotificationForPetentialZetoCommand request)
        {
            return commandProcessor.ProcessAsync<EmailNotificationForPetentialZetoCommand, bool>(request);
        }
    }
}
