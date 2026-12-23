using Petronas.Data.Infrastructure;
using Petronas.Model.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Domain.Helpers
{
    public static class UaucFunctionHelper
    {
        public static string GetReportChannel(bool? isGeneratedByPublicForm, bool? isFromMobile)
        {
            if (isGeneratedByPublicForm.HasValue && isGeneratedByPublicForm.Value)
                return "Public Form";

            if (isFromMobile.HasValue && isFromMobile.Value)
                return "Mobile apps";

            return "Web";
        }

        public static List<Guid> GetLowestLocation(IPetronasUnitOfWork unitOfWork, Guid mdEnterpriseId, List<Guid> locationIds)
        {
            var query = from l in unitOfWork.MDLocationRepository.GetQuery().Where(l => locationIds.Contains(l.Id) && l.IsActive && l.MDEnterpriseId == mdEnterpriseId)
                        join c in unitOfWork.MDLocationRepository.GetQuery().Where(x => x.MDEnterpriseId == mdEnterpriseId && x.IsActive)
                            on l.Id equals c.LocationParentId into children
                        from c in children.DefaultIfEmpty()
                        where c == null
                        select l.Id;

            var result = query.ToList();
            return result;
        }

        public static void UpdateUserDepartment(IPetronasUnitOfWork unitOfWork, Guid? userId, Guid? departmentId, Guid enterpriseId, bool isUpdateFromUserProfile = false)
        {
            if(!userId.HasValue) return;

            if (!departmentId.HasValue && !isUpdateFromUserProfile) 
                return;

            var department = departmentId.HasValue
                                ? unitOfWork.MDLocationRepository.GetQuery().FirstOrDefault(x => x.Id == departmentId.Value && x.MDEnterpriseId == enterpriseId)
                                : null;
            var isProceedToUpdated = isUpdateFromUserProfile || department != null;
            if (!isProceedToUpdated)
                return;

            var userDep = unitOfWork.UserDepartmentMappingRepository.GetQuery().FirstOrDefault(x => x.UserId == userId.Value && x.EnterpriseId == enterpriseId);
            if(userDep == null)
            {
                userDep = new Model.Entities.UserDepartmentMapping
                {
                    UserId = userId.Value,
                    DepartmentId = departmentId,
                    EnterpriseId = enterpriseId,
                    IsActive = true,
                    InsertedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
               };
               unitOfWork.UserDepartmentMappingRepository.Add(userDep);
               return;
            }
            if(isUpdateFromUserProfile || (!userDep.DepartmentId.HasValue && departmentId.HasValue))
            {
                userDep.DepartmentId = departmentId;
                unitOfWork.UserDepartmentMappingRepository.Update(userDep);
            }
        }

        public static Guid? GetUserDepartmentId(IPetronasUnitOfWork unitOfWork, Guid? userId, Guid? enterpriseId)
        {
            if (!userId.HasValue || !enterpriseId.HasValue)
                return null;

            var userDep = unitOfWork.UserDepartmentMappingRepository.GetQuery().FirstOrDefault(x => x.UserId == userId.Value && x.EnterpriseId == enterpriseId);
            return userDep != null ? userDep.DepartmentId : null;
        }
    }
}
