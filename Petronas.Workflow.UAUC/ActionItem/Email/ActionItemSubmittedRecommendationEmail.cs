using Autofac;
using log4net;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Workflow.Base;
using Petronas.Workflow.UAUC.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.ActionItem.Email
{
    public class ActionItemSubmittedRecommendationEmail : WorkflowEmailBase
    {
        private readonly ILog ilog = log4net.LogManager.GetLogger("CustomImplementation");
        private readonly IPetronasUnitOfWork unitOfWork;
        public ActionItemSubmittedRecommendationEmail(IPetronasUnitOfWork unitOfWork, IComponentContext context)
            : base(context)
        {
            this.unitOfWork = unitOfWork;
            ilog.Info("Running Action Item Submitted Recommendation Email ");
        }

        public override async Task<bool> IsSendEmail()
        {
            string upstream = string.IsNullOrEmpty(Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"])) ? "Upstream" : Convert.ToString(ConfigurationManager.AppSettings["EnterpriseUpstream"]);
            var opuIds = WorkflowUaucHelper.GetListEnterpriseIdByEnterpriseNameParent(UnitOfWork, upstream);
            var mdEnterpriseId = Guid.Parse(GetPropValue(WorkflowExecutionParam.UpdatingData, "MDEnterpriseId").ToString());
            if (opuIds.Any() && opuIds.Contains(mdEnterpriseId))
            {
                return false;
            }

            //Need Get Pre State
            var preState = UnitOfWork.WorkflowHistoryRepository.GetQuery()
              .Where(a => a.RecordId.Equals(WorkflowExecutionParam.RecordId)).OrderByDescending(t => t.InsertedAt).FirstOrDefault()
              ?.FromState;
            var recommendation = GetPropValue(WorkflowExecutionParam.UpdatingData, "Recommendation") != null
                    ? GetPropValue(WorkflowExecutionParam.UpdatingData, "Recommendation").ToString()
                    : string.Empty;
            if (!string.IsNullOrEmpty(recommendation) && (Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft.Equals(preState)
                       || Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Initial.Equals(preState)))
            {
                return true;
            }
            else
            {
                return false;
            }

        }

        protected override async Task<object> GetEmailModel()
        {
            return WorkflowExecutionParam.ParamDatas;
        }

        protected override async Task<List<Guid>> GetAttachmentIds()
        {
            return new List<Guid>();
        }

        protected override Task<List<Guid>> GetUserIds()
        {
            var recordId = WorkflowExecutionParam.RecordId;
            var locations = unitOfWork.ActionItemRecommendedLocationRepository
                .GetQuery()
                .Where(x => x.ActionItemId == recordId)
                .Select(x => new
                {
                    x.LocationId,
                    x.IsORCF
                })
                .ToList();

            return base.GetUserIds();
        }



    }
}
