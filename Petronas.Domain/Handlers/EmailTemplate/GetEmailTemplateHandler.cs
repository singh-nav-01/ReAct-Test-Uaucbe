using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class GetEmailTemplateHandler : BaseHandler, ICommandHandler<GetByIdCommand, EmailTemplateViewModel>
    {
        public GetEmailTemplateHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager, IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public async Task<EmailTemplateViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var result = await unitOfWork.EmailTemplateRepository.GetQuery(m => m.Id == request.Id)
                .Select(m => new EmailTemplateViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    EmailSubject = m.EmailSubject,
                    EmailBody = m.EmailBody,
                    IsActive = m.IsActive
                })
                .FirstOrDefaultAsync();

            return result;
        }
    }
}
