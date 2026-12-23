using IP.Products.Model.UAUCIntegration;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Helpers
{
    public static class UaucReportActivityHelper
    {
        public static async Task CreateUpdateUAUCReportActivity(IPetronasUnitOfWork unitOfWork, IApplicationSignInManager signInManager, Guid? mdEnterpriseId,
                                  Guid uaucReportId, List<Guid> activityInsertIds, List<UAUCReportActivityIntegration> lstActivitys)
        {
            var currentOpuId = mdEnterpriseId.HasValue ? mdEnterpriseId.Value : signInManager.ListSelectedOpuIds.FirstOrDefault();

            var lstActivityByEnterprise = unitOfWork.MDActivityRepository.GetQuery().Where(a => a.MDEnterpriseId == currentOpuId);
            var activitYIds = lstActivityByEnterprise.Select(c => c.Id).ToList();

            List<Guid> activityIds = new List<Guid>();
            var checkExistOthers = lstActivitys.Where(l => l.Name.Contains("Others")).FirstOrDefault();

            if (checkExistOthers != null)
            {
                var OthersExistActivityUAUCId = unitOfWork.MDActivityRepository.GetQuery()
                                              .Where(a => a.MDEnterpriseId == currentOpuId && a.Name == "Others")
                                              .Select(a => a.Id).FirstOrDefault();

                if (OthersExistActivityUAUCId != Guid.Empty && OthersExistActivityUAUCId != null)
                {
                    var OthersActivityFromHSEId = lstActivitys.Where(l => l.Name.Contains("Others")).Select(l => l.Id).FirstOrDefault();

                    activityInsertIds[activityInsertIds.FindIndex(ind => ind.Equals(OthersActivityFromHSEId))] = OthersExistActivityUAUCId;

                    activityIds = activityInsertIds;

                }
                else
                {
                    activityIds = await unitOfWork.MDActivityRepository.GetQuery(t => activitYIds.Contains(t.Id) && activityInsertIds.Contains(t.Id))
                     .Select(t => t.Id).ToListAsync();
                }

            }
            else
            {
                activityIds = await unitOfWork.MDActivityRepository.GetQuery(t => activitYIds.Contains(t.Id) && activityInsertIds.Contains(t.Id))
               .Select(t => t.Id).ToListAsync();
            }

            await CreateUpdateUAUCReportActivity(unitOfWork, uaucReportId, activityIds);
        }

        public static async Task CreateUpdateUAUCReportActivity(IPetronasUnitOfWork unitOfWork, Guid uaucReportId, List<Guid> activityIds)
        {
            if (activityIds == null)
            {
                activityIds = new List<Guid>();
            }

            var existedActivityofCurrentReport = await unitOfWork.UAUCReportActivityRepository.GetQuery()
                                                    .Where(x => !x.IsDeleted && x.UAUCReportId == uaucReportId).ToListAsync();

            var uaucReportItem = await unitOfWork.UAUCReportRepository.GetByIdAsync(uaucReportId);
            var activityQuery = unitOfWork.MDActivityRepository.GetQuery();

            if (!existedActivityofCurrentReport.Any())
            {
                foreach (var activityId in activityIds)
                {
                    var newEntity = new Petronas.Model.Entities.UAUC.UAUCReportActivity
                    {
                        Id = Guid.NewGuid(),
                        UAUCReportId = uaucReportId,
                        UAUCReport = uaucReportItem,
                        ActivityId = activityId
                    };

                    unitOfWork.UAUCReportActivityRepository.Add(newEntity);
                }
            }
            else
            {
                // get list of all new Item (item that exist in command but not in list get from DB)
                var listNewItem =
                    activityIds.Where(x => existedActivityofCurrentReport.All(t => t.ActivityId != x));

                // get list of all Delete Item (item that not exist in command but present in list get from DB)
                var listDeleteItem =
                    existedActivityofCurrentReport.Where(x => activityIds.All(t => t != x.ActivityId));

                // Start Create new item
                foreach (var newEntity in listNewItem
                    .Select(item => new Petronas.Model.Entities.UAUC.UAUCReportActivity
                    {
                        Id = Guid.NewGuid(),
                        UAUCReport = uaucReportItem,
                        UAUCReportId = uaucReportId,
                        ActivityId = item
                    }))
                {

                    unitOfWork.UAUCReportActivityRepository.Add(newEntity);
                }

                // Delete all item in listDeleteItem
                foreach (var item in listDeleteItem)
                {
                    item.IsDeleted = true;

                    unitOfWork.UAUCReportActivityRepository.Update(item);
                }
            }

            var activityNames = activityQuery.Where(x => activityIds.Contains(x.Id)).Select(x => x.Name).ToList();
            if (activityNames.Any())
                uaucReportItem.ActivityNames = ";" + string.Join(";", activityNames) + ";";
            else
                uaucReportItem.ActivityNames = null;
        }
    }
}
