using Petronas.Domain.Commands.Services;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Services
{
    public interface IEmailService
    {
        Task<bool> EmailServiceForEndorserAsync(EmailServiceForEndorserCommand request);
        Task<bool> EmailServiceNearRepeatAndDuplicateAsync(EmailServiceNearRepeatToEndorserCommand request);
        Task<bool> EmailServiceNotificationPotentialZetoViolations(EmailNotificationForPetentialZetoCommand request);
    }
}
