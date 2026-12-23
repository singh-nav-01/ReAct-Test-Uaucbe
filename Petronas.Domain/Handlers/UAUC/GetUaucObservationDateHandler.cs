using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.UAUC;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUC
{
    public class GetUaucObservationDateHandler : BaseHandler, ICommandHandler<GetByIdCommand, DateTime?>
    {

        public GetUaucObservationDateHandler(IPetronasUnitOfWork unitOfWork,
            PetronasUserManager userManager,
            IUserIdentity userIdentity,
            IApplicationSignInManager signInManager) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public UaucReportViewModel Execute(GetByIdCommand request)
        {
            throw new System.NotImplementedException();
        }

        public async Task<DateTime?> ExecuteAsync(GetByIdCommand request)
        {
            var recordId = request.Id;

            return await unitOfWork.UAUCReportRepository.GetQuery(t => t.Id == request.Id).Select(t => t.ObservationDateTime)
                .FirstOrDefaultAsync();
        }
    }
}
