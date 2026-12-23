using Petronas.Core.Command;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Model.Entities;
using System;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class UpdateQualityCheckingCriteriaHandler : BaseHandler, ICommandHandler<UpdateQualityCheckingCriteriaCommand, bool>
    {
        public UpdateQualityCheckingCriteriaHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<bool> ExecuteAsync(UpdateQualityCheckingCriteriaCommand request)
        {
            if (request.BuId != Guid.Empty)
            {
                var qualityCheckingCriteriaItem = unitOfWork.QualityCheckingCriteriaRepository.GetById(request.BuId);
                if (qualityCheckingCriteriaItem == null)
                {
                    qualityCheckingCriteriaItem = new QualityCheckingCriteria()
                    {
                        Id = request.BuId
                    };
                    unitOfWork.QualityCheckingCriteriaRepository.Add(qualityCheckingCriteriaItem);
                }
                else
                {
                    unitOfWork.QualityCheckingCriteriaRepository.Update(qualityCheckingCriteriaItem);
                }

                qualityCheckingCriteriaItem.IsLocation = request.ListQualityCheckingCriteria.Contains("Location");
                qualityCheckingCriteriaItem.IsPeople = request.ListQualityCheckingCriteria.Contains("People");
                qualityCheckingCriteriaItem.IsActivity = request.ListQualityCheckingCriteria.Contains("Activity");
                qualityCheckingCriteriaItem.IsEntity = request.ListQualityCheckingCriteria.Contains("Entity");
                qualityCheckingCriteriaItem.IsActive = true;

                return unitOfWork.SaveChanges() > 0;
            }

            return false;
        }
    }
}
