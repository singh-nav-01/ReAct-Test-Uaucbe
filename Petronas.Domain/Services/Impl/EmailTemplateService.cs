using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Commands.EmailTemplate;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class EmailTemplateService : BaseService, IEmailTemplateService
    {
        public EmailTemplateService(ICommandProcessor commandProcessor) : base(commandProcessor)
        {
        }

        public Task<EmailTemplateViewModel> GetAsync(GetByIdCommand request)
        {
            return commandProcessor.ProcessAsync<GetByIdCommand, EmailTemplateViewModel>(request);
        }

        public Task<PaginatedResult<EmailTemplateViewModel>> SearchAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, PaginatedResult<EmailTemplateViewModel>>(request);
        }

        public Task<List<EmailTemplateViewModel>> GetAllAsync(SearchCommand request)
        {
            return commandProcessor.ProcessAsync<SearchCommand, List<EmailTemplateViewModel>>(request);
        }

        public Task<bool> CreateUpdateAsync(CreateUpdateEmailTemplateCommand request)
        {
            return commandProcessor.ProcessAsync<CreateUpdateEmailTemplateCommand, bool>(request);
        }
        public Task<bool> CreateAsync(CreateEmailTemplateCommand request)
        {
            return commandProcessor.ProcessAsync<CreateEmailTemplateCommand, bool>(request);
        }
        public Task<bool> UpdateAsync(UpdateEmailTemplateCommand request)
        {
            return commandProcessor.ProcessAsync<UpdateEmailTemplateCommand, bool>(request);
        }
        public Task<bool> DeleteByIdAsync(DeleteEmailTemplateByIdCommand request)
        {
            return commandProcessor.ProcessAsync<DeleteEmailTemplateByIdCommand, bool>(request);
        }

        public Task<int> DeleteAsync(DeleteAllByIdCommand<EmailTemplate> request)
        {
            return commandProcessor.ProcessAsync<DeleteAllByIdCommand<EmailTemplate>, int>(request);
        }
    }
}
