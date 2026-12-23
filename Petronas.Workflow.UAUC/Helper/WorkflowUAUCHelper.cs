using Petronas.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Workflow.UAUC.Helper
{
    public class EnterpriseParentViewModel
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
    }
    public static class WorkflowUaucHelper
    {
        public static List<Guid> GetListEnterpriseIdByEnterpriseNameParent(IPetronasUnitOfWork unitOfWork, string opuNameParent)
        {
            var enterpriseParent = unitOfWork.MDEnterpriseRepository
                .GetQuery().FirstOrDefault(t => t.Name == opuNameParent);

            if (enterpriseParent == null)
            {
                return new List<Guid>();
            }

            var lstEnterprises = unitOfWork.MDEnterpriseRepository.GetQuery().Select(t =>
                new EnterpriseParentViewModel()
                {
                    Id = t.Id,
                    ParentId = t.EnterpriseParentId
                }).ToList();

            var enterpriseParentId = enterpriseParent.Id;

            var lstEnterpriseIds = new List<Guid>()
            {
                enterpriseParentId
            };

            var oupIds = GetChildEnterprise(lstEnterprises, lstEnterpriseIds, enterpriseParentId);

            return oupIds;
        }

        private static List<Guid> GetChildEnterprise(List<EnterpriseParentViewModel> lstEnterprises, List<Guid> lstOpuIds,
            Guid parentId)
        {
            var lstChildId = lstEnterprises
                .Where(l => l.ParentId.HasValue && l.ParentId == parentId)
                .Select(t => t.Id)
                .ToList();

            if (lstChildId.Any())
            {
                foreach (var child in lstChildId)
                {
                    lstOpuIds.Add(child);
                    GetChildEnterprise(lstEnterprises, lstOpuIds, child);
                }
            }

            return lstOpuIds;

        }

        public static List<Guid> GetParentLocation(IPetronasUnitOfWork unitOfWork, List<Guid> lstLocationIds,
            Guid childId)
        {
            var chil = unitOfWork.MDLocationRepository
                .GetQuery()
                .FirstOrDefault(l => l.Id == childId && l.LocationParentId.HasValue);

            if (chil != null && chil.LocationParentId.HasValue)
            {
                lstLocationIds.Add(chil.LocationParentId.Value);
                GetParentLocation(unitOfWork, lstLocationIds, chil.LocationParentId.Value);
            }

            return lstLocationIds;

        }
    }
}
