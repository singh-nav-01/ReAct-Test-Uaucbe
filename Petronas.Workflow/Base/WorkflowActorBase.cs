using Autofac;
using Petronas.Model;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowActorBase : InformationBase
    {
        public WorkflowActorBase(IComponentContext container) : base(container)
        {
        }

        public WorkflowActorExecutionViewModel Actor { get; set; }

        public async Task<bool> IsAllowed()
        {
            //action contains Custom Implementation
            if (!string.IsNullOrEmpty(Actor.CustomImplementation))
            {
                var lstUserIds = await UserIds();
                return lstUserIds.Contains(SignInManager.CurrentUserId);
            }

            //action doesn't contain Custom Implementation
            if (SignInManager.CurrentUser == null)
                return false;

            if (Actor != null && Actor.IsFilterByMdEnterprise && Actor.RoleId.HasValue &&
                Actor.RoleId.Value != Guid.Empty)
            {
                var opuId = GetRecordOpuId();

                // Item doesn't belong to any opus, allow it to be accessed by everyone.
                if (!opuId.HasValue)
                {
                    opuId = SignInManager.ListSelectedOpuIds.FirstOrDefault();

                    if (opuId == Guid.Empty)
                        return true;
                }

                // User has role in the selected opu.
                var hasRoleExistedInOpu = UnitOfWork.RoleGroupPropertyUserMappingRepository.GetQuery(d =>
                        d.UserId == SignInManager.CurrentUserId
                        && d.RoleGroupProperty.RoleId == Actor.RoleId
                        && d.RoleGroupProperty.MDEnterpriseId == opuId)
                    .Any();

                if (!hasRoleExistedInOpu || !CurrentUserRoleIds.Contains(Actor.RoleId.Value))
                    return false;
            }
            else
            {
                var isRoleAllow =
                    !Actor.RoleId.HasValue ||
                    Actor.RoleId.Value == Guid.Empty //TODO - code review: need to remove Guid Empty case
                    || CurrentUserRoleIds != null &&
                    CurrentUserRoleIds.Contains(Actor.RoleId.Value);
                if (!isRoleAllow)
                    return false;
            }

            return string.IsNullOrEmpty(Actor.ParameterValue)
                   || GetActorByParam(Actor.ParameterValue).HasValue &&
                   SignInManager.CurrentUser.Id.ToString() ==
                   GetActorByParam(Actor.ParameterValue).Value.ToString();
        }

        private Guid? GetRecordOpuId()
        {
            // Support for record belong to single MdEnterpiseId
            if (WorkflowExecutionParam.UpdatingData is ISingleEnterpriseBase)
            {
                var record = (ISingleEnterpriseBase)WorkflowExecutionParam.UpdatingData;
                return record.MDEnterpriseId;
            }
            else
            {
                var mdEnterpriseId = GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId") != null
                     ? GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString()
                     : string.Empty;
                if (!string.IsNullOrEmpty(mdEnterpriseId))
                {
                    return Guid.Parse(mdEnterpriseId);
                }
            }

            return null;
        }

        public async Task<List<Guid>> ListAllUserId()
        {
            if (!string.IsNullOrEmpty(Actor.CustomImplementation))
                return await UserIds();
            if (!string.IsNullOrEmpty(Actor.ParameterValue))
            {
                var userId = GetActorByParam(Actor.ParameterValue);

                if (userId.HasValue)
                    return new List<Guid> { userId.Value };
            }
            else if (Actor.RoleId.HasValue)
            {
                return await UnitOfWork.RoleRepository.GetQueryById(Actor.RoleId.Value)
                    .SelectMany(m => m.Users.Select(n => n.UserId))
                    .ToListAsync();
            }
            return new List<Guid>();
        }

        public virtual async Task<List<Guid>> UserIds()
        {
            if (!string.IsNullOrEmpty(Actor.ParameterValue))
            {
                var userId = GetActorByParam(Actor.ParameterValue);

                if (userId.HasValue)
                    return new List<Guid> { userId.Value };
            }
            else
            {
                if (Actor.RoleId.HasValue)
                {
                    var role = UnitOfWork.RoleRepository.GetById(Actor.RoleId.Value);
                    if (role != null)
                        return role.Users.Select(t => t.UserId).ToList();
                }
            }
            return new List<Guid>();
        }


        private Guid? GetActorByParam(string actorParameter)
        {
            if (actorParameter.StartsWith("[") && actorParameter.EndsWith("]") && actorParameter.Contains("."))
            {
                var param = actorParameter.Substring(1, actorParameter.Length - 2);
                var paramName = param.Split('.')[0];
                var propertyName = param.Split('.')[1];
                if (WorkflowExecutionParam.ParamDatas.ContainsKey(paramName))
                    try
                    {
                        var userId = new Guid(GetPropValue(WorkflowExecutionParam.ParamDatas[paramName], propertyName)
                            .ToString());
                        return userId;
                    }
                    catch
                    {
                        var userName = GetPropValue(WorkflowExecutionParam.ParamDatas[paramName], propertyName);
                        var user = UnitOfWork.UserRepository.GetQuery(t => t.UserName == userName).FirstOrDefault();
                        if (user != null)
                            return user.Id;
                    }
            }

            return null;
        }
    }
}