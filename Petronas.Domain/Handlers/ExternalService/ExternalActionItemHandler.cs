using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.ExternalService
{
    public class ExternalActionItemCommand
    {
    }
    public class ExternalActionItemResponse
    {
        public List<ExternalActionItemDto> Items { get; set; } = new List<ExternalActionItemDto>();
        public int ClosedNotOverdue { get; set; }
        public int ClosedOverdue { get; set; }
        public int CompletedNotOverdue { get; set; }
        public int CompletedOverdue { get; set; }
        public int OpenNotOverdue { get; set; }
        public int OpenOverdue { get; set; }
    }
    public class ExternalActionItemDto
    {
        public string ActionItemNo { get; set; }
        public string ActionDescription { get; set; }
        public string ActionItemSource { get; set; }
        public string Location { get; set; }
        public string ActionParty { get; set; }
        public List<string> OtherActionParty { get; set; }
        public string ActionVerifier { get; set; }
        public List<string> OtherActionVerifier { get; set; }
        public DateTime DueDate { get; set; }
        public string ActionItemCompletionStatus { get; set; }
        public string ActionItemWorkflowStatus { get; set; }
        public string Opu { get; set; }
        public string Priority { get; set; }
        public string UrlToDetail { get; set; }
        public DateTime? CompletionDate { get; set; }
        public Guid ActionItemId { get; set; }

    }

    public class ExternalActionItemHandler : ICommandHandler<ExternalActionItemCommand, AppResult<ExternalActionItemResponse>>
    {
        private readonly IPetronasUnitOfWork _unitOfWork;

        public ExternalActionItemHandler(IPetronasUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<AppResult<ExternalActionItemResponse>> ExecuteAsync(ExternalActionItemCommand query)
        {
            try
            {
                var completionStatus = await _unitOfWork.EnumerationItemRepository
                    .GetQuery(t => t.Enumeration.Name == Constant.Enumeration.UAUCActionCompletionStatus)
                    .Select(t => new { t.Id, t.Name }).ToListAsync();

                var priorities = await _unitOfWork.PriorityRepository.GetQuery().Select(t => new { t.Id, t.Name }).ToListAsync();
                var opus = await _unitOfWork.MDEnterpriseRepository.GetQueryWithInactive(t => true).Select(t => new { t.Id, t.Name }).ToListAsync();

                var clientUrl = CommonHelper.GetAppSetting(Constant.Configuration.CLIENT_URL);


                var rawData = _unitOfWork.ActionItemRepository.GetQuery().AsNoTracking().Select(t => new
                {
                    t.UAUCReport.ReportNo,
                    t.RunningNumber,
                    t.ActionDescription,
                    Location = t.UAUCReport.Location.Name,
                    ActionParty = t.ActionPartyUser.Email,
                    ActionVerifier = t.ActionVerifierUser.Email,
                    t.DueDate,
                    t.CompletionStatusId,
                    t.Id,
                    t.Status,
                    t.MDEnterpriseId,
                    t.PriorityId,
                    OtherActionParty = t.ActionItemOtherActionParties.Select(p => p.UserId).ToList(),
                    OtherActionVerifier = t.ActionVerifiers.Where(p => p.UserId.HasValue).Select(p => p.UserId.Value).ToList(),
                    t.UpdatedAt,
                    t.FindingId,
                    t.UAUCReportId,
                    t.CompletionDate
                }).ToList();

                var lstUserIds = rawData.SelectMany(t => t.OtherActionParty).Select(t => t).ToList();
                lstUserIds.AddRange(rawData.SelectMany(t => t.OtherActionVerifier).Select(t => t).ToList());
                var lstEmails = await _unitOfWork.UserRepository.GetQuery(t => lstUserIds.Contains(t.Id)).Select(t => new { t.Id, t.Email }).ToListAsync();

                var items = rawData.Select(t => new ExternalActionItemDto
                {
                    ActionDescription = t.ActionDescription,
                    ActionItemCompletionStatus = completionStatus.Where(c => c.Id == t.CompletionStatusId).Select(c => c.Name).FirstOrDefault(),
                    ActionItemNo = $"ACT/{t.ReportNo}/{t.RunningNumber:D4}",
                    ActionItemSource = "HSSE UAUC",
                    ActionItemWorkflowStatus = t.Status,
                    ActionParty = t.ActionParty,
                    ActionVerifier = t.ActionVerifier,
                    DueDate = t.DueDate,
                    Location = t.Location,
                    Opu = opus.Where(c => c.Id == t.MDEnterpriseId).Select(c => c.Name).FirstOrDefault(),
                    Priority = priorities.Where(c => c.Id == t.PriorityId).Select(c => c.Name).FirstOrDefault(),
                    OtherActionParty = lstEmails.Where(c => t.OtherActionParty.Contains(c.Id)).Select(c => c.Email).ToList(),
                    OtherActionVerifier = lstEmails.Where(c => t.OtherActionVerifier.Contains(c.Id)).Select(c => c.Email).ToList(),
                    UrlToDetail = $"{clientUrl}/web/uauc-report/details/{t.UAUCReportId}?tab=Action Item&findingId={t.FindingId}&actionItemId={t.Id}",
                    CompletionDate = t.CompletionDate,
                    ActionItemId = t.Id
                }).ToList();

                var lstClosedStatus = new List<string>()
                {
                    Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
                    Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled,
                };

                var lstNotOpenStatus = new List<string>()
                {
                    Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionVerified,
                    Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.ActionCancelled,
                    Constant.UAUC.WorkflowStatus.ActionItemWorkflowStatus.Draft,
                };

                var completedId = completionStatus.Where(t => t.Name == Constant.EnumerationItem.Completed).Select(c => c.Id).FirstOrDefault();

                var countTransformed = rawData.Select(t => new { t.Status, t.CompletionStatusId, DueDate = t.DueDate.Date.AddDays(1), t.UpdatedAt }).ToList();

                var result = new ExternalActionItemResponse
                {
                    Items = items,
                    ClosedNotOverdue = countTransformed.Count(t => lstClosedStatus.Contains(t.Status) && t.UpdatedAt < t.DueDate),
                    ClosedOverdue = countTransformed.Count(t => lstClosedStatus.Contains(t.Status) && t.UpdatedAt >= t.DueDate),
                    CompletedNotOverdue = countTransformed.Count(t => t.CompletionStatusId == completedId && t.UpdatedAt < t.DueDate),
                    CompletedOverdue = countTransformed.Count(t => t.CompletionStatusId == completedId && t.UpdatedAt >= t.DueDate),
                    OpenNotOverdue = countTransformed.Count(t => !lstNotOpenStatus.Contains(t.Status) && DateTime.Now < t.DueDate),
                    OpenOverdue = countTransformed.Count(t => !lstNotOpenStatus.Contains(t.Status) && DateTime.Now >= t.DueDate),
                };

                return AppResult<ExternalActionItemResponse>.Ok(result);
            }
            catch (Exception ex)
            {
                return AppResult<ExternalActionItemResponse>.Fail(ex.StackTrace.ToString());
            }
        }


    }
}
