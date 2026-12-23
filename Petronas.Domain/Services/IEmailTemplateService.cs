using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.EmailTemplate;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services
{
    public interface IEmailTemplateService
    {
        Task<EmailTemplateViewModel> GetAsync(GetByIdCommand request);
        Task<PaginatedResult<EmailTemplateViewModel>> SearchAsync(SearchCommand request);
        Task<List<EmailTemplateViewModel>> GetAllAsync(SearchCommand request);
        Task<bool> CreateUpdateAsync(CreateUpdateEmailTemplateCommand request);
        Task<bool> CreateAsync(CreateEmailTemplateCommand request);
        Task<bool> UpdateAsync(UpdateEmailTemplateCommand request);
        Task<bool> DeleteByIdAsync(DeleteEmailTemplateByIdCommand request);
        Task<int> DeleteAsync(DeleteAllByIdCommand<EmailTemplate> request);
    }
}
