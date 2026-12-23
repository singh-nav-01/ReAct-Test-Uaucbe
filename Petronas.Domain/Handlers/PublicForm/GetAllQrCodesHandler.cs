using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class GetAllQrCodesHandler : BaseHandler, ICommandHandler<GetAllQrCodesCommand, PaginatedResult<QrCodeViewModel>>
    {
        public GetAllQrCodesHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<PaginatedResult<QrCodeViewModel>> ExecuteAsync(GetAllQrCodesCommand request)
        {
            var qrcodes = unitOfWork.QrCodeRepository.GetQuery();

            #region filter
            if (request.OpuId.HasValue)
            {
                List<Guid> lstLoctions = new List<Guid>();
                var locations = unitOfWork.MDLocationRepository.GetQuery().Where(x => x.MDEnterpriseId == request.OpuId.Value).ToList();
                EnterpriseLocationHelper.GetLowerLocationIds(locations, null, lstLoctions);
                qrcodes = qrcodes.Where(x => x.OpuId == request.OpuId.Value && lstLoctions.Contains(x.LocationId));
            }

            if (request.LocationIds != null)
            {
                qrcodes = qrcodes.Where(x => request.LocationIds.Contains(x.LocationId));
            }

            if (request.IsActive.HasValue)
            {
                qrcodes = qrcodes.Where(x => x.IsActive == request.IsActive.Value);
            }

            if (request.ActionById.HasValue)
            {
                qrcodes = qrcodes.Where(x => x.InsertedById == request.ActionById.Value);
            }

            if(request.FromDate.HasValue)
            {
                qrcodes = qrcodes.Where(x => DbFunctions.TruncateTime(x.InsertedAt) >= DbFunctions.TruncateTime(request.FromDate.Value));
            }
            if (request.ToDate.HasValue)
            {
                qrcodes = qrcodes.Where(x => DbFunctions.TruncateTime(x.InsertedAt) <= DbFunctions.TruncateTime(request.ToDate.Value));
            }

            #endregion

            var query = from qr in qrcodes
                        join ent in unitOfWork.MDEnterpriseRepository.GetQuery()
                            on qr.OpuId equals ent.Id
                        join loc in unitOfWork.MDLocationRepository.GetQuery()
                            on qr.LocationId equals loc.Id
                        join usrIn in unitOfWork.UserRepository.GetQuery()
                            on qr.InsertedById equals usrIn.Id
                        join usrUp in unitOfWork.UserRepository.GetQuery()
                            on qr.UpdatedById equals usrUp.Id
                        select new { qr, EnterpriseName = ent.Name, LocationName = loc.Name, ActionBy = usrIn.DisplayName, UpdatedBy = usrUp.DisplayName };

            var totalCount = query.Count();

            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
                query = query.OrderBy(x => x.EnterpriseName).ThenBy(x => x.LocationName);

            var result = await query.Skip(request.PageNumber * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new QrCodeViewModel
                {
                    Id = x.qr.Id,
                    OpuName = x.EnterpriseName,
                    LocationName = x.LocationName,
                    ActionBy = x.ActionBy,
                    Active = x.qr.IsActive ? "Active" : "InActive",
                    QrCodeDate = x.qr.InsertedAt,
                    UpdatedAt = x.qr.UpdatedAt,
                    UpdatedBy = x.UpdatedBy
                }).ToListAsync();
            result.ForEach(t => { t.UpdatedAt = t.UpdatedAt.ConvertToLocalTime(); });
            return new PaginatedResult<QrCodeViewModel>(
                request.PageNumber,
                request.PageSize,
                totalCount,
                result);
        }
    }
}
