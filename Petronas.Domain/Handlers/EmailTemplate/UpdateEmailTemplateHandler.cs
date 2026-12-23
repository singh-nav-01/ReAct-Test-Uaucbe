using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.EmailTemplate;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class UpdateEmailTemplateHandler : BaseHandler, ICommandHandler<UpdateEmailTemplateCommand, bool>
    {
        public UpdateEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {

        }

        public async Task<bool> ExecuteAsync(UpdateEmailTemplateCommand request)
        {
            var entity = await unitOfWork.EmailTemplateRepository.GetQuery().FirstOrDefaultAsync(m => m.Id == request.Id);
            if (entity == null) return false;  //no entity found

            //update data
            entity.Description = request.Description;
            entity.Name = request.Name;
            entity.EmailSubject = request.EmailSubject;
            entity.EmailBody = request.EmailBody;
            entity.IsActive = request.IsActive;

            unitOfWork.EmailTemplateRepository.Update(entity);
            return await unitOfWork.SaveChangesAsync() > 0;
        }
    }
}