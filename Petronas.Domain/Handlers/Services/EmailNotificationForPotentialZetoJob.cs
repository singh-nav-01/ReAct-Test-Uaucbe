using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Threading.Tasks;
using Petronas.Domain.Services.Services;
using Petronas.Domain.Commands.Services;

namespace Petronas.Domain.Handlers.Services
{
    public interface IEmailNotificationForPotentialZetoJob
    {
        Task RunAsync();
    }

    public class EmailNotificationForPotentialZetoJob : IEmailNotificationForPotentialZetoJob
    {
        private readonly IEmailService _emailService;

        public EmailNotificationForPotentialZetoJob(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task RunAsync()
        {
            try
            {
                await _emailService.EmailServiceNotificationPotentialZetoViolations(new EmailNotificationForPetentialZetoCommand());
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("EmailNotificationForPotentialZetoJob failed", ex);
            }
        }
    }
}
