using Autofac;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Model.Entities;
using Petronas.Workflow.Model;
using Petronas.Workflow.Model.ExecutionViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.Base
{
    public class WorkflowEmailBase : InformationBase
    {
        protected string EmailTemplateName { get; set; }

        private List<string> _toEmails;
        private List<string> _ccEmails;
        private List<string> _bccEmails;
        private List<Guid> _attachments;
        private EmailTempleteModel _emailTempleteModel;
        private object _emailModel;

        public WorkflowEmailExecutionViewModel WorkflowStateEmail { get; set; }

        public WorkflowEmailBase(IComponentContext container) : base(container)
        {
        }

        public virtual async Task<bool> IsSendEmail()
        {
            return true;
        }

        protected virtual async Task<object> GetEmailModel()
        {
            return WorkflowExecutionParam.UpdatingData;
        }

        protected virtual async Task<List<Guid>> GetUserIds()
        {
            // TODO: update type for actor
            var actorIds = WorkflowStateEmail.Actors
                .Where(t => t.Type == WorkflowEmailAuthorizeType.To).Select(t => t.Id);
            var lstUserIds = new List<Guid>();
            foreach (var actorId in actorIds)
            {
                if (WorkflowExecutionParam.ActorDictionary.ContainsKey(actorId))
                    lstUserIds.AddRange(WorkflowExecutionParam.ActorDictionary[actorId]);
            }
            return lstUserIds;
        }

        protected virtual async Task<List<string>> GetEmails()
        {
            return new List<string>();
        }

        protected ActionItem GetActionItem(Guid actionId)
        {
            return UnitOfWork.ActionItemRepository.GetById(actionId);
        }

        protected virtual async Task<List<Guid>> GetCcUserIds()
        {
            // TODO: update type for actor
            var actorIds = WorkflowStateEmail.Actors
                .Where(t => t.Type == WorkflowEmailAuthorizeType.Cc).Select(t => t.Id);
            var lstUserIds = new List<Guid>();
            foreach (var actorId in actorIds)
            {
                if (WorkflowExecutionParam.ActorDictionary.ContainsKey(actorId))
                    lstUserIds.AddRange(WorkflowExecutionParam.ActorDictionary[actorId]);
            }
            return lstUserIds;
        }

        protected virtual async Task<List<Guid>> GetBccUserIds()
        {
            return new List<Guid>();
        }

        protected virtual async Task<List<Guid>> GetAttachmentIds()
        {
            return new List<Guid>();
        }

        protected virtual bool IsSendToAllInOneEmail()
        {
            return true;
        }

        protected virtual bool IsUseParam()
        {
            return true;
        }

        protected virtual bool IsSendBasedOnRole()
        {
            return false;
        }

        private async Task GetUserEmailFromIds()
        {
            List<Guid> allUserIds = new List<Guid>();
            List<Guid> toUserIds = new List<Guid>();
            List<string> toEmails = new List<string>();
            List<Guid> ccUserIds = new List<Guid>();
            List<Guid> bccUserIds = new List<Guid>();

            toUserIds = await GetUserIds();
            toEmails = await GetEmails();
            allUserIds.AddRange(toUserIds);
            ccUserIds = await GetCcUserIds();
            bccUserIds = await GetBccUserIds();

            allUserIds.AddRange(ccUserIds);
            allUserIds.AddRange(bccUserIds);

            allUserIds = allUserIds.Distinct().ToList();

            var allEmails = await UnitOfWork.UserRepository.GetQuery().Where(t => allUserIds.Contains(t.Id))
                .Select(t => new { t.Id, t.Email }).ToListAsync();

            _toEmails = allEmails.Where(t => toUserIds.Contains(t.Id)).Select(t => t.Email).ToList();
            _toEmails.AddRange(toEmails);
            _ccEmails = allEmails.Where(t => ccUserIds.Contains(t.Id)).Select(t => t.Email).ToList();
            _bccEmails = allEmails.Where(t => bccUserIds.Contains(t.Id)).Select(t => t.Email).ToList();
        }

        private async Task<EmailTempleteModel> GetEmailTempleteModel()
        {
            _emailTempleteModel = await UnitOfWork.EmailTemplateRepository.GetQuery().
                    Where(t => t.Id == WorkflowStateEmail.EmailTemplateId.Value)
                    .Select(t => new EmailTempleteModel
                    {
                        EmailBody = t.EmailBody,
                        EmailSubject = t.EmailSubject
                    }).FirstOrDefaultAsync();

            return _emailTempleteModel;
        }

        private string GetCustomizeEmailSubject()
        {
            if (WorkflowStateEmail.EmailTemplateId.HasValue)
            {
                if (IsUseParam())
                {
                    return ReplaceByParam(_emailTempleteModel.EmailSubject);
                }

                return StringExtensions.GetStringBodyFromTemplete(_emailTempleteModel.EmailSubject, _emailModel,
                    string.Format("{0}_Subject", WorkflowStateEmail.EmailTemplateName));
            }

            return ReplaceByParam(WorkflowStateEmail.Subject);
        }

        private string GetCustomizeEmailBody()
        {
            if (WorkflowStateEmail.EmailTemplateId.HasValue)
            {
                if (IsUseParam())
                {
                    return ReplaceByParam(_emailTempleteModel.EmailBody);
                }
                return StringExtensions.GetStringBodyFromTemplete(_emailTempleteModel.EmailBody, _emailModel,
                    string.Format("{0}_Body", WorkflowStateEmail.EmailTemplateName));
            }
            return ReplaceByParam(WorkflowStateEmail.Body);
        }

        private void InsertEmailQueue(List<String> receiverEmails)
        {
            EmailQueue newEmailQueue = new EmailQueue
            {
                EmailTemplate = EmailTemplateName,
                ReceiverEmails = string.Join(";", receiverEmails),
                CCEmails = string.Join(";", _ccEmails),
                BCCEmails = string.Join(";", _bccEmails),
                EmailTitle = GetCustomizeEmailSubject(),
                EmailContent = GetCustomizeEmailBody(),
                Attachments = string.Join(";", _attachments.Select(t => t.ToString())),
                IsBodyHtml = true
            };
            UnitOfWork.EmailQueueRepository.Add(newEmailQueue);
        }

        public async Task SendEmail()
        {
            await GetUserEmailFromIds();

            if (WorkflowStateEmail.EmailTemplateId.HasValue)
            {
                _emailTempleteModel = await GetEmailTempleteModel();

                if (_emailTempleteModel == null) return;
            }

            _emailModel = await GetEmailModel();


            _attachments = await GetAttachmentIds();

            if (IsSendToAllInOneEmail())
            {
                InsertEmailQueue(_toEmails);
                return;
            }

            foreach (string email in _toEmails)
            {
                InsertEmailQueue(new List<string>() { email });
            }

        }

    }
}
