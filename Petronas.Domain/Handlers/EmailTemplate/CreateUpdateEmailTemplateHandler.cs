using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.EmailTemplate;
using System;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class CreateUpdateEmailTemplateHandler : BaseHandler, ICommandHandler<CreateUpdateEmailTemplateCommand, bool>
    {
        public CreateUpdateEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<bool> ExecuteAsync(CreateUpdateEmailTemplateCommand request)
        {
            if (request.Id != Guid.Empty)
            {
                var result = await UpdateEmailTemplate(request);
                return result;
            }
            else
            {
                var result = await CreateEmailTemplate(request);
                return result;
            }
        }

        private async Task<bool> CreateEmailTemplate(CreateUpdateEmailTemplateCommand request)
        {
            var repository = unitOfWork.EmailTemplateRepository;
            var exist = await repository.GetQuery().AnyAsync(x => x.Name == request.Name);
            if (exist)
            {
                throw new ArgumentException("The Email Template Name already exists.");
            }

            var id = Guid.NewGuid();
            var entity = new Model.Entities.EmailTemplate
            {
                Id = id,
                Description = request.Description,
                Name = request.Name,
                EmailSubject = request.EmailSubject,
                EmailBody = request.EmailBody
            };

            repository.Add(entity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }

        private async Task<bool> UpdateEmailTemplate(CreateUpdateEmailTemplateCommand request)
        {
            var id = request.Id;
            var repository = unitOfWork.EmailTemplateRepository;

            // validate
            var exist = await repository.GetQuery().AnyAsync(x => x.Name == request.Name && x.Id != id);
            if (exist)
            {
                throw new ArgumentException("The Email Template Name already exists.");
            }

            var entity = await repository.GetQuery().SingleOrDefaultAsync(i => i.Id == id);

            if (entity == null)
            {
                return false;  //no entity found
            }

            entity.Description = request.Description;
            entity.Name = request.Name;
            entity.EmailSubject = request.EmailSubject;
            entity.EmailBody = request.EmailBody;
            repository.Update(entity);

            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}
