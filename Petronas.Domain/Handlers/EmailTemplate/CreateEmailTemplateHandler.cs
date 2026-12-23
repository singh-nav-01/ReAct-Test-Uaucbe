using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.EmailTemplate;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class CreateEmailTemplateHandler : BaseHandler, ICommandHandler<CreateEmailTemplateCommand, bool>
    {
        public CreateEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<bool> ExecuteAsync(CreateEmailTemplateCommand request)
        {
            var isInvalid = await unitOfWork.EmailTemplateRepository.GetQuery().AnyAsync(x => x.Name == request.Name);
            if (isInvalid)
            {
                throw new ArgumentException("The Email Template Name already exists.");
            }

            var entity = new Model.Entities.EmailTemplate
            {
                Id = request.Id ?? Guid.NewGuid(),
                Description = request.Description,
                Name = request.Name,
                EmailSubject = request.EmailSubject,
                EmailBody = request.EmailBody,
                IsActive = request.IsActive
            };

            unitOfWork.EmailTemplateRepository.Add(entity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}