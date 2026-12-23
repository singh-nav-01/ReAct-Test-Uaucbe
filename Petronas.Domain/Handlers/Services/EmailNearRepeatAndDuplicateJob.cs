using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Threading.Tasks;
using Petronas.Domain.Services.Services;
using Petronas.Domain.Commands.Services;

namespace Petronas.Domain.Handlers.Services
{
    public interface IEmailNearRepeatAndDuplicateJob
    {
        Task RunAsync();
    }

    public class EmailNearRepeatAndDuplicateJob : IEmailNearRepeatAndDuplicateJob
    {
        private readonly IEmailService _emailService;

        public EmailNearRepeatAndDuplicateJob(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task RunAsync()
        {
            try
            {
                await _emailService.EmailServiceNearRepeatAndDuplicateAsync(new EmailServiceNearRepeatToEndorserCommand());
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("EmailNearRepeatAndDuplicateJob failed", ex);
            }
        }
    }
}
