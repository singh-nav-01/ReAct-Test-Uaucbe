using Petronas.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Helpers
{
    public class EnterpriseHelperEnterpriseItem
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
    }

    public static class EnterpriseHelper
    {

        public static List<Guid> GetListEnterpriseIdByEnterpriseNameParent(IPetronasUnitOfWork unitOfWork,
            string opuNameParent)
        {
            var enterpriseParent = unitOfWork.MDEnterpriseRepository
                .GetQuery().FirstOrDefault(t => t.Name == opuNameParent);

            var lstEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery().Select(t =>
                new EnterpriseHelperEnterpriseItem()
                {
                    Id = t.Id,
                    ParentId = t.EnterpriseParentId
                }).ToList();

            if (enterpriseParent == null)
            {
                return new List<Guid>();
            }

            var enterpriseParentId = enterpriseParent.Id;

            var lstEnterpriseIds = new List<Guid>()
            {
                enterpriseParentId
            };

            var oupIds = GetChildEnterprise(lstEnterprises, lstEnterpriseIds, enterpriseParentId);

            return oupIds;
        }

        public static List<Guid> GetListEnterpriseIdByEnterpriseIdParent(IPetronasUnitOfWork unitOfWork,
            Guid opuParentId)
        {
            var enterpriseParentId = unitOfWork.MDEnterpriseRepository.GetQuery()
                .Where(t => t.Id == opuParentId).Select(m => m.Id).FirstOrDefault();
            if (enterpriseParentId == null)
            {
                return new List<Guid>();
            }

            var lstEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery().Select(t =>
                new EnterpriseHelperEnterpriseItem()
                {
                    Id = t.Id,
                    ParentId = t.EnterpriseParentId
                }).ToList();

            var lstEnterpriseIds = new List<Guid>()
            {
                enterpriseParentId
            };

            var oupIds = GetChildEnterprise(lstEnterprises, lstEnterpriseIds, enterpriseParentId);

            return oupIds;
        }

        public static List<Guid> GetListEnterpriseParentId(Guid enterpriseId, List<Guid> lstEnterpriseId)
        {
            var enterpriseParentId = GlobalStaticCache.ListEnterprises.FirstOrDefault(x => x.Id == enterpriseId && x.ParentId.HasValue)?.ParentId;

            if (enterpriseParentId.HasValue)
            {
                lstEnterpriseId.Add(enterpriseParentId.Value);

                GetListEnterpriseParentId(enterpriseParentId.Value, lstEnterpriseId);
            }

            return lstEnterpriseId;
        }

        private static List<Guid> GetChildEnterprise(List<EnterpriseHelperEnterpriseItem> lstEnterprises,
            List<Guid> lstOpuIds,
            Guid parentId)
        {
            var lstChildIds = lstEnterprises
                .Where(l => l.ParentId.HasValue && l.ParentId == parentId)
                .Select(t => t.Id)
                .ToList();

            if (lstChildIds.Any())
            {
                foreach (var child in lstChildIds)
                {
                    lstOpuIds.Add(child);
                    parentId = child;
                    GetChildEnterprise(lstEnterprises, lstOpuIds, child);
                }
            }

            return lstOpuIds;

        }
    }
}
