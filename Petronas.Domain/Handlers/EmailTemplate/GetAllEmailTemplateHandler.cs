using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class GetAllEmailTemplateHandler : BaseHandler, ICommandHandler<SearchCommand, List<EmailTemplateViewModel>>
    {
        public GetAllEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {

        }

        public async Task<List<EmailTemplateViewModel>> ExecuteAsync(SearchCommand request)
        {
            var result = await unitOfWork.EmailTemplateRepository.GetQuery()
                .OrderBy(m => m.Name)
                .Select(m => new EmailTemplateViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    EmailSubject = m.EmailSubject,
                    EmailBody = m.EmailBody,
                    Description = m.Description,
                    IsActive = m.IsActive,
                    UpdatedAt = m.UpdatedAt,
                    UpdatedBy = m.UpdatedBy != null ? m.UpdatedBy.DisplayName : null
                })
                .ToListAsync();

            return result;
        }
    }
}
