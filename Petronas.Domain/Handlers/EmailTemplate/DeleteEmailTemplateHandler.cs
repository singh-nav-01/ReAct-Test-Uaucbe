using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.EmailTemplate;
using System.Data.Entity;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.EmailTemplate
{
    public class DeleteEmailTemplateHandler : BaseHandler, ICommandHandler<DeleteEmailTemplateByIdCommand, bool>
    {
        public DeleteEmailTemplateHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(DeleteEmailTemplateByIdCommand request)
        {
            var entity = await unitOfWork.EmailTemplateRepository.GetQuery().SingleOrDefaultAsync(i => i.Id == request.Id);
            if (entity != null)
            {
                unitOfWork.EmailTemplateRepository.Delete(entity);
                return await unitOfWork.SaveChangesAsync() > 0;
            }

            return false;
        }
    }
}
