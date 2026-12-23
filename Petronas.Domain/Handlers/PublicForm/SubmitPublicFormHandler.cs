using Autofac;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Core.Helpers;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Base;
using Petronas.Workflow.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SubmitPublicFormHandler : BaseHandler, ICommandHandler<UAUCReportPublicFormCommand, string>
    {
        private readonly IComponentContext _componentContext;

        public SubmitPublicFormHandler(IPetronasUnitOfWork unitOfWork, IComponentContext componentContext) : base(unitOfWork)
        {
            _componentContext = componentContext;
        }

        public async Task<string> ExecuteAsync(UAUCReportPublicFormCommand request)
        {
            var entity = unitOfWork.UAUCReportRepository.GetQuery().FirstOrDefault(x => x.Id == request.Id);
            if (entity != null)
                return string.Empty;

            if (!string.IsNullOrEmpty(request.ObservationOnlyTime))
            {
                request.ObservationDateTime = DateTimeHelper.CombineDateAndTimeToDateTime(request.ObservationDateTime.ToString("MM/dd/yyyy"), request.ObservationOnlyTime);
            }

            var oracleCompanyObj = unitOfWork.OracleCompanyRepository.GetQuery().FirstOrDefault(d => d.Oid == request.CompanyOid);
            var observationUser = unitOfWork.UserRepository.GetQuery().FirstOrDefault(x => x.Email == request.ObserverEmail || x.Email == request.ObserverEmail + ".my");

            entity = new UAUCReport
            {
                Id = request.Id,
                TypeOfSubmission = Constant.UAUC.SubmitReportType.SubmitOwnReport,
                IsSubmitOwnReport = true,
                IsRegisteredUser = observationUser != null,
                ReporterId = observationUser != null ? observationUser.Id : (Guid?)null,
                Reporter = request.Reporter,
                ObserverEmail = request.ObserverEmail,
                HazardClassification = request.ObservationType,
                IsUnsafeAct = request.ObservationType == Constant.UAUC.HazardClassification.UnsafeAct,
                IsUnsafeCondition = request.ObservationType == Constant.UAUC.HazardClassification.UnsafeCondition,
                IsSafeAct = request.ObservationType == Constant.UAUC.HazardClassification.SafeAct,
                ObservationDateTime = request.ObservationDateTime,
                Observation = request.Observation,
                CorrectionImmediateAction = request.CorrectionImmediateAction,
                ActionTaken = request.ActionTaken,
                StopWork = request.IsStopWork,
                LevelId = request.LevelId,
                MDEnterpriseId = request.OpuId,
                LocationId = request.LocationIds.First(),
                CompanyOid = request.CompanyOid,
                OracleCompanyName = oracleCompanyObj != null ? oracleCompanyObj.Name : string.Empty,
                Department = oracleCompanyObj != null ? oracleCompanyObj.Name : string.Empty,
                IsSyncFromUhse = false,
                IsResolveMySelf = request.IsResolveMySelf,
                PtwRelated = request.PtwRelated,
                PtwNumber = request.PtwNumber,
                ActivityPerformedBy = request.ActivityPerformedBy,
                NumberOfPeopleObserved = request.NumberOfPeopleObserved,
                IsZezoViolation = request.IsZezoViolation,
                ZetoRuleId = request.ZetoRuleId,
                IsGeneratedByPublicForm = true,
                IsFromMobile = false,
                Status = Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed,
                IsStaff = observationUser != null && observationUser.CredentialSourceId.HasValue,
                UpdatedAt = DateTime.Now,
                InsertedAt = DateTime.Now,
                SubmittedDate = DateTime.Now,
                EndorsedDate = DateTime.Now,
                BuId = EnterpriseLocationHelper.GetHigherIdByLowerLevelId(unitOfWork, request.OpuId, Constant.EnterpriseType.BusinessUnit)
            };
            if(entity.TypeOfSubmission == Constant.UAUC.SubmitReportType.SubmitOwnReport && observationUser != null)
            {
                entity.UpdatedById = observationUser.Id;
                entity.InsertedById = observationUser.Id;
            }

            var opu = await unitOfWork.MDEnterpriseRepository.GetQuery().Where(t => t.Id == request.OpuId).FirstOrDefaultAsync();
            AutoGenerateHelper.UpdateUaucNumber(unitOfWork, opu.AcronymName, entity, request.OpuId, opu.UhseTenantId);

            if(request.ObservationType == Constant.UAUC.HazardClassification.UnsafeAct && request.ActivityId.HasValue)
            {
                await UaucReportActivityHelper.CreateUpdateUAUCReportActivity(unitOfWork, entity.Id, new List<Guid>{ request.ActivityId.Value });
            }

            var checklistIds = request.ObservationChecklistIds != null ? request.ObservationChecklistIds.Select(x => x.Id).ToList() : null;
            if (checklistIds != null)
            {
                var lstChecklistObjs = unitOfWork.MDCheckListRepository
                            .GetQuery(t => checklistIds.Contains(t.Id))
                            .Select(t => new
                            {
                                Name = t.Name,
                                ParentName = t.Parent.Name
                            })
                            .OrderBy(t => t.Name)
                            .ToList();

                entity.Checklist = string.Join(";", lstChecklistObjs.Select(d => d.Name));

                await UaucReportCheckListHelper.CreateUpdateUAUCReportCheckList(unitOfWork, entity.Id, checklistIds);
            }

            InsertEmailQueue(entity, request.QrCodeId);

            var wfBase = new WorkflowConfigurationBase(_componentContext);
            await wfBase.StateInvokedManually(WorkflowConfigurationConstant.WorkflowName.UAUCReport, Constant.UAUC.WorkflowStatus.UAUCReportWorkflowStatus.Closed, entity.Id, new WorkflowExecutionParam
                    {
                        UpdatingData = entity,
                        Title = entity.Observation,
                        ReferenceNo = entity.ReportNo,
                        RecordId = entity.Id,
                        IsIntegration = true,
                        TriggerByDisplayName = request.Reporter,
                        OnPostCommandExecution = (recordId, wfCommand, state) =>
                        {
                            entity.Status = state.DisplayName;
                            return "";
                        }
                    });
            await unitOfWork.SaveChangesAsync();

            return entity.ReportNo;
        }

        private void InsertEmailQueue(UAUCReport entity, Guid qrCodeId)
        {
            if(string.IsNullOrEmpty(entity.ObserverEmail)) return;

            var qrCode = unitOfWork.QrCodeRepository.GetById(qrCodeId);
            if(qrCode == null) return;

            var toCCs = !string.IsNullOrEmpty(qrCode.ContactPerson1Number) ? qrCode.ContactPerson1Number : string.Empty;
            toCCs = toCCs + (!string.IsNullOrEmpty(qrCode.ContactPerson2Number) ? ";" + qrCode.ContactPerson2Number : string.Empty);

            var content = "<div>"+
                          "<p><strong> Dear Reporter / Observer,</strong></p>"+
                          "<p style='margin-top: 25px;'> You have successfully submitted UAUC report via public form.Please refer to the report details below:</p>"+
                          "<div style='margin-top: 25px;'>" +
                            "<table><tbody>"+
                                "<tr><th style='background-color:#d9d9d9; text-align:center; min-width: 250px'>Ref No</th> <th style='background-color:#d9d9d9; text-align:center; min-width: 250px'> Observation type</th>" +
                                    "<th style='background-color:#d9d9d9; text-align:center; min-width: 250px'> Action Date &amp; Time</th> <th style='background-color:#d9d9d9; text-align:center; min-width: 250px'> Status </th></tr>" +
                                "<tr><td style='text-align:center'>{0}</td> <td style='text-align:center'>{1}</td><td style='text-align:center'>{2}</td><td style='text-align:center'>{3}</td></tr>" +
                            "</tbody></table>" +
                          "</div>" + 
                          "<p style='margin-top: 25px;'>We appreciate your effort in submitting UAUC report.</p>" +
                          "<p>This is computer-generated notification, signature is not required.</p>" +
                          "<img src = 'https://hsseuauc.petronas.com/api/content/images/footer-email.png' />" +
                          "</div>";
            var emailContent = string.Format(content, entity.ReportNo, entity.HazardClassification, entity.InsertedAt.ConvertToLocalTimeString(Constant.DateTimeFormat), entity.Status);
            unitOfWork.EmailQueueRepository.Add(new EmailQueue
            {
                ReceiverEmails = entity.ObserverEmail,
                CCEmails = toCCs,
                EmailTitle = string.Format("[No action Required] UAUC Public Form Submission: 'UAUC Incident {0}'", entity.ReportNo),
                EmailContent = emailContent,
                IsBodyHtml = true,
                TrialCount = 0,
                IsDeleted = false,
            });
        }
    }
}
