using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.MasterData.MDEnterprise;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MasterData.MDEnterprise
{
    public class SyncMDEnterpriseHandler : BaseHandler, ICommandHandler<List<MdEnterpriseSyncCommand>, bool>
    {
        public SyncMDEnterpriseHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
        
        public async Task<bool> ExecuteAsync(List<MdEnterpriseSyncCommand> lstrequest)
        {
            try
            {
                var lstEnterprise = await unitOfWork.MDEnterpriseRepository.GetQuery(true).ToListAsync();
                var lstEnterpriseType = await unitOfWork.EnumerationItemRepository.GetQuery(true)
                    .Where(m => m.Enumeration.Name == Constant.EnumerationName.EnterpriseType)
                    .Select(m => m.Id)
                    .ToListAsync();
                foreach (var request in lstrequest)
                {
                    var entity = lstEnterprise.FirstOrDefault(x => x.Id == request.Id);
                    if (entity == null)
                    {
                        //Add new Enterprise
                        entity = new Model.Entities.MDEnterprise
                        {
                            Id = request.Id,
                            Name = request.Name,
                            Description = request.Description,
                            EnterpriseParentId = request.ParentEnterpriseId == Guid.Empty ? null : request.ParentEnterpriseId,
                            EnterpriseTypeId = lstEnterpriseType.Contains(request.EnterpriseTypeId) ? request.EnterpriseTypeId : Guid.Empty,
                            IsActive = request.IsActive,
                            IsDomestic = request.IsDomestic,
                            CountryId = request.CountryId,
                            Order = request.Sequence,
                            SHIELDValue = request.SHIELDValue
                        };
                        unitOfWork.MDEnterpriseRepository.Add(entity);

                    }
                    else
                    {
                        entity.Id = request.Id;
                        entity.Name = request.Name;
                        entity.Description = request.Description;
                        entity.EnterpriseParentId = request.ParentEnterpriseId == Guid.Empty ? null : request.ParentEnterpriseId;
                        entity.EnterpriseTypeId = lstEnterpriseType.Contains(request.EnterpriseTypeId) ? request.EnterpriseTypeId : entity.EnterpriseTypeId;
                        entity.IsActive = request.IsActive;
                        entity.IsDomestic = request.IsDomestic;
                        entity.CountryId = request.CountryId;
                        entity.Order = request.Sequence;
                        entity.SHIELDValue = request.SHIELDValue;
                        unitOfWork.MDEnterpriseRepository.Update(entity);

                    }
                }
                await unitOfWork.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
