using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel.MasterData;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.Priority
{
    public class GetPriorityByIdHandler : BaseHandler, ICommandHandler<GetByIdCommand, PriorityViewModel>
    {
        public GetPriorityByIdHandler(IPetronasUnitOfWork unitOfWork, PetronasUserManager userManager,
            IUserIdentity userIdentity) :
            base(unitOfWork, userManager, userIdentity)
        {
        }

        public PriorityViewModel Execute(GetByIdCommand request)
        {
            throw new NotImplementedException();
        }

        public async Task<PriorityViewModel> ExecuteAsync(GetByIdCommand request)
        {
            var today = DateTime.Now;

            DateTime dueDate;

            var result = await unitOfWork.PriorityRepository.GetQuery(true).Where(m => m.Id == request.Id)
                .Select(m => new PriorityViewModel
                {
                    Id = m.Id,
                    Name = m.Name,
                    Description = m.Description,
                    Duration = m.Duration,
                    IsActive = m.IsActive,
                    DurationCategory = m.DurationCategory,
                }).FirstOrDefaultAsync();

            if (result != null)
            {
                if (string.IsNullOrEmpty(result.DurationCategory))
                {
                    dueDate = today.AddDays(result.Duration);
                }
                else if (result.DurationCategory.Equals("Month(s)"))
                {
                    dueDate = today.AddMonths(result.Duration);
                }
                else
                {
                    dueDate = today.AddDays(result.Duration);
                }
                result.DueDate = dueDate;

            }
            return result;
        }
    }
}