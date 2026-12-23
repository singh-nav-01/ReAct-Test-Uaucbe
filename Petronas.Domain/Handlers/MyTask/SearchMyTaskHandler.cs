using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Extensions;
using Petronas.Data.Infrastructure;
using Petronas.Data.Managers;
using Petronas.Domain.Commands.MyTask;
using Petronas.Domain.Helpers;
using Petronas.Domain.ViewModel.MyTask;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers.MyTask
{
    public class SearchMyTaskHandler : BaseHandler, ICommandHandler<SearchMyTaskCommand, PaginatedResult<MyTasksViewModel>>
    {
        private readonly IApplicationSignInManager _signInManager;

        public SearchMyTaskHandler(IApplicationSignInManager signInManager, IPetronasUnitOfWork unitOfWork) :
            base(unitOfWork)
        {
            _signInManager = signInManager;
        }

        public async Task<PaginatedResult<MyTasksViewModel>> ExecuteAsync(SearchMyTaskCommand request)
        {
            var pageIndex = request.PageNumber;

            var currentUserName = _signInManager.CurrentUserName;
            if (string.IsNullOrEmpty(currentUserName))
                throw new ArgumentException(Constant.ErrorFromServer + "Current username is null.");

            Guid userId = _signInManager.CurrentUserId;
            List<Guid> userRoleIds = await unitOfWork.UserRepository.GetQueryAsNoTracking().Where(t => t.Id == userId)
                .SelectMany(t => t.Roles.Select(r => r.RoleId))
                .ToListAsync();

            //var tasks = unitOfWork.WorkflowTaskViewAuthorizeRepository.GetQueryAsNoTracking()
            //    .Where(t => ((t.UserId == userId && !t.RoleId.HasValue) || (t.UserId == userId && t.RoleId.HasValue && userRoleIds.Contains(t.RoleId.Value))) &&
            //                t.WorkflowTaskView != null)
            //    .Select(t => t.WorkflowTaskView)
            //    .Distinct();

            var tasks = unitOfWork.WorkflowTaskViewRepository.GetQueryAsNoTracking().Where(t => t.WorkflowTaskViewAuthorizes.Any(u => u.UserId == userId && (!u.RoleId.HasValue || userRoleIds.Contains(u.RoleId.Value))));

            var today = DateTime.Today;

            switch (request.TaskType)
            {
                case Constant.TaskType.Overdue:
                    tasks = tasks.Where(d => d.DueDate.HasValue && d.DueDate < today
                        && d.Status != Constant.TaskStatus.Completed);
                    break;
                case Constant.TaskType.Pending:
                    tasks = tasks.Where(d => (!d.DueDate.HasValue || d.DueDate >= today)
                        && d.Status != Constant.TaskStatus.Completed);
                    break;
            }

            var totalCount = tasks.Count();
            var query = tasks.Select(t => new MyTasksViewModel
            {
                Id = t.Id,
                RecordId = t.ViewedRecordId,
                URL = t.Url,
                RequireAction = t.RequireAction,
                DueDate = t.DueDate,
                From = t.From,
                ReferenceNo = t.ReferenceNo,
                Title = t.Title,
                RecordStatus = t.RecordStatus,
                TaskInternalName = t.TaskInternalName,
                TaskStatus = t.Status,
                FromId = t.InsertedById,
                InsertedAt = t.InsertedAt,
                UpdatedAt = t.UpdatedAt,
            }).Distinct();

            //Order
            if (!string.IsNullOrEmpty(request.OrderBy))
                query = query.OrderByExtensition(request.OrderBy, request.OrderDirection);
            else
            {
                switch (request.TaskType)
                {
                    case Constant.TaskType.Overdue:
                        query = query.OrderByDescending(o => o.DueDate).ThenByDescending(d => d.InsertedAt);
                        break;
                    case Constant.TaskType.Pending:
                        query = query.OrderByDescending(o => o.InsertedAt);
                        break;
                    default:
                        query = query.OrderByDescending(o => o.UpdatedAt);
                        break;
                }
            }

            var allTaskViews = new List<MyTasksViewModel>();

            if (!request.Notification)
            {
                allTaskViews = await query.Skip(pageIndex * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();
                allTaskViews.ForEach(t =>
                {
                    t.InsertedAt = t.InsertedAt.ConvertToLocalTime();
                });
                return new PaginatedResult<MyTasksViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    allTaskViews);
            }
            else
            {

                allTaskViews = await query.Take(5).ToListAsync();
                allTaskViews.ForEach(t =>
                {
                    t.InsertedAt = t.InsertedAt.ConvertToLocalTime();
                });

                return new PaginatedResult<MyTasksViewModel>(
                    request.PageNumber,
                    request.PageSize,
                    totalCount,
                    allTaskViews);
            }

        }
    }
}
