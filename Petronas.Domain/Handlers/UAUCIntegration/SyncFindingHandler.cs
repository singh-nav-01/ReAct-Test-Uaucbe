using IP.Products.Model.UAUCIntegration;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.UAUCIntegration
{
    public partial class SyncDataFromHseHandler : BaseHandler, ICommandHandler<UAUCIntegrationModel, List<IntegrationResponseModel>>
    {
        #region Finding

        private async Task<Finding> CreateFinding(FindingIntegrationModel request)
        {
            var workflowState = string.Empty;

            var uaucReport = await unitOfWork.UAUCReportRepository.GetByIdAsync(request.UAUCReportId);
            var enterpriseId = unitOfWork.MDEnterpriseRepository.GetManyWithInactive(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefault();

            var InserterUserName = StringFormatHelper.AddCredentialSource(request.InsertedByName);
            var inserter = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == InserterUserName).FirstOrDefaultAsync();
            if (inserter == null)
            {
                inserter = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.InsertedByName).FirstOrDefaultAsync();
            }

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var findingCategoryId = unitOfWork.MDFindingCategoryRepository.GetQuery(c => c.Name.Equals(request.FindingCategoryName, StringComparison.InvariantCultureIgnoreCase))
                .Select(d => d.Id).FirstOrDefault();

            //if (enterpriseId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            var entity = new Finding
            {
                Id = request.Id,
                WorkflowInstanceId = Guid.Empty,
                RunningNumber = request.RunningNumber,
                FindingCategoryId = findingCategoryId,
                FindingDetails = request.FindingDetails,
                UAUCReportId = request.UAUCReportId,
                MDEnterpriseId = enterpriseId,
                IsDeleted = request.IsDeleted,
                InsertedAt = request.InsertedAt,
                InsertedById = inserter != null ? (Guid)inserter.Id : Guid.Empty,
                UpdatedAt = request.UpdatedAt,
                UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty
            };
            unitOfWork.FindingRepository.AddWithoutLog(entity);

            switch (request.Status)
            {
                case Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft:
                    workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft;
                    break;
                case Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open:
                    workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open;
                    break;
                case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed:
                    workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed;
                    break;
            }

            var wfBase = new WorkflowConfigurationBase(_componentContext);

            await wfBase.StateInvokedManually(
                WorkflowConfigurationConstant.WorkflowName.UAUCFinding, workflowState, entity.Id,
                new WorkflowExecutionParam
                {
                    UpdatingData = entity,
                    Title = entity.FindingDetails,
                    ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.FindingNo,
                        uaucReport.ReportNo, request.RunningNumber),
                    RecordId = entity.Id,
                    IsIntegration = true,
                    TriggerByDisplayName = !string.IsNullOrEmpty(inserter.DisplayName) ? inserter.DisplayName : request.InsertedByName,
                    OnPostCommandExecution = (recordId, wfCommand, state) =>
                    {
                        entity.Status = state.DisplayName;
                        return "";
                    }
                });

            await unitOfWork.SaveChangesAsync();

            return entity;
        }

        private async Task<Finding> UpdateFinding(FindingIntegrationModel request)
        {
            var workflowState = string.Empty;
            var entity = await unitOfWork.FindingRepository.GetByIdAsync(request.Id);

            var UpdaterUserName = StringFormatHelper.AddCredentialSource(request.UpdatedByName);
            var updater = await unitOfWork.UserRepository.GetQuery()
                .Where(a => a.UserName == UpdaterUserName).FirstOrDefaultAsync();
            if (updater == null)
            {
                updater = await unitOfWork.UserRepository.GetQuery()
                    .Where(a => a.UserName == request.UpdatedByName).FirstOrDefaultAsync();
            }

            var enterpriseId = unitOfWork.MDEnterpriseRepository.GetManyWithInactive(c => c.UhseTenantId == request.TenantId)
                .Select(d => d.Id).FirstOrDefault();

            var findingCategoryId = unitOfWork.MDFindingCategoryRepository.GetQuery(c => c.Name.Equals(request.FindingCategoryName, StringComparison.InvariantCultureIgnoreCase))
                .Select(d => d.Id).FirstOrDefault();

            //if (enterpriseId == null)
            //    throw new ArgumentException(Constant.ErrorFromServer + "Can not detect enterprise. Please try again!");

            if (entity != null)
            {
                #region update
                entity.FindingCategoryId = findingCategoryId;
                entity.FindingDetails = request.FindingDetails;
                entity.MDEnterpriseId = enterpriseId;
                entity.UpdatedAt = request.UpdatedAt;
                entity.UpdatedById = updater != null ? (Guid)updater.Id : Guid.Empty;

                unitOfWork.FindingRepository.UpdateWithoutLog(entity);


                switch (request.Status)
                {
                    case Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft:
                        workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Draft;
                        break;
                    case Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open:
                        workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Open;
                        break;
                    case Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed:
                        workflowState = Constant.UAUC.WorkflowStatus.FindingWorkflowStatus.Closed;
                        break;
                }

                var wfBase = new WorkflowConfigurationBase(_componentContext);
                await wfBase.StateInvokedManually(
                    WorkflowConfigurationConstant.WorkflowName.UAUCFinding, workflowState, entity.Id,
                    new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.FindingDetails,
                        ReferenceNo = AutoGenerateHelper.GetTitleByUaucNumber(Constant.UAUC.ReferenceNoFormat.FindingNo, entity.UAUCReport.ReportNo, entity.RunningNumber),
                        RecordId = entity.Id,
                        IsIntegration = true,
                        TriggerByDisplayName = !string.IsNullOrEmpty(updater?.DisplayName) ? updater.DisplayName : request.UpdatedByName,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });

                await unitOfWork.SaveChangesAsync();
                return entity;

                #endregion
            }

            return new Finding();
        }

        #endregion
    }

}
