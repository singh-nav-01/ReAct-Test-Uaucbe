using Petronas.Core.Common;
using Petronas.Core.Helpers;
using System;
using System.Threading.Tasks;
using Petronas.Domain.Services.Services;
using Petronas.Domain.Commands.Services;

namespace Petronas.Domain.Handlers.Services
{
    public interface IEmailToEndorserJob
    {
        Task RunAsync();
    }

    public class EmailToEndorserJob : IEmailToEndorserJob
    {
        private readonly IEmailService _emailService;

        public EmailToEndorserJob(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task RunAsync()
        {
            try
            {
                await _emailService.EmailServiceForEndorserAsync(new EmailServiceForEndorserCommand());
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteLog("EmailToEndorserJob failed", ex);
            }
        }
    }
}