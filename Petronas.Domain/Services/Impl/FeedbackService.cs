using AutoMapper;
using ClosedXML.Excel;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Core.Helpers.CustomAttributes;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands.Feedback;
using Petronas.Domain.Helpers;
using Petronas.Domain.Models.Feedback;
using Petronas.Domain.ViewModel;
using Petronas.Domain.ViewModel.Feedback;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Domain.Services.Impl
{
    public class FeedbackService : BaseService, IFeedbackService
    {
        private readonly IPetronasUnitOfWork _unitOfWork;
        public FeedbackService(ICommandProcessor commandProcessor, IPetronasUnitOfWork unitOfWork) : base(commandProcessor)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<FeedbackDto> Create(FeedbackCreateCommand command)
        {
            var year = DateTime.Now.Year;
            var query = _unitOfWork.FeedbackRepository.GetQuery(t => t.InsertedAt.Year == year);

            var runningNumber = query.Any()
                ? _unitOfWork.FeedbackRepository.GetQuery(t => t.InsertedAt.Year == year)
                    .Max(t => t.RunningNumber) + 1
                : 1;

            var feedback = new Feedback()
            {
                Comment = command.Comment,
                Category = command.Type,
                Rating = command.Rating,
                RunningNumber = runningNumber,
                ReferenceNumber = $"UAUC/FEEDBACK/{year}/{runningNumber:D4}",
                Status = Constant.FeedbackConstant.PendingForReview
            };

            _unitOfWork.FeedbackRepository.Add(feedback);

            await _unitOfWork.SaveChangesAsync();

            var submmiterEmail = _unitOfWork.UserRepository.GetQuery(x => x.Id == feedback.InsertedById)
                                    .FirstOrDefault()?.Email;

            var receiverEmails = new List<string> { submmiterEmail };

            SendEmailNotification(receiverEmails, feedback);

            return Mapper.Map<Feedback, FeedbackDto>(feedback);
        }

        public async Task<PaginatedResult<FeedbackDto>> Search(FeedbackSearchQuery request)
        {
            var query = _unitOfWork.FeedbackRepository.GetQuery();
            query = FilterByRequest(request, query);

            var userQuery = _unitOfWork.UserRepository.GetQuery();

            var joinedQuery = from q in query
                              join user in userQuery on q.InsertedById equals user.Id
                              select new
                              {
                                  q.Category,
                                  q.Comment,
                                  q.Id,
                                  q.InsertedAt,
                                  q.Rating,
                                  Submitter = user.Email,
                                  q.Status,
                                  q.ReferenceNumber
                              };

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(t => t.InsertedAt);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var paged = await joinedQuery.Skip((request.PageNumber) * request.PageSize).Take(request.PageSize)
                .ToListAsync();

            var data = paged.Select(t => new FeedbackDto()
            {
                Rating = t.Rating,
                Comment = t.Comment,
                Category = t.Category,
                SubmissionDate = t.InsertedAt.ToString("dd MMM yyyy"),
                Id = t.Id,
                Submitter = t.Submitter,
                Status = t.Status,
                ReferenceNumber = t.ReferenceNumber
            });

            return new PaginatedResult<FeedbackDto>(request.PageNumber, request.PageSize, query.Count(),
                data);
        }

        public async Task<ExportExcelFeedbackViewModel> ExportExcelFeedBackAsync(ExportExcelFeedbackCommand request)
        {
            var query = _unitOfWork.FeedbackRepository.GetQuery();
            query = FilterByRequest(request, query);

            var userQuery = _unitOfWork.UserRepository.GetQuery();

            var joinedQuery = from q in query
                              join user in userQuery on q.InsertedById equals user.Id
                              select new
                              {
                                  q.Category,
                                  q.Comment,
                                  q.Id,
                                  q.InsertedAt,
                                  q.Rating,
                                  Submitter = user.Email,
                                  q.Status,
                                  q.ReferenceNumber
                              };

            if (string.IsNullOrEmpty(request.OrderBy))
            {
                joinedQuery = joinedQuery.OrderByDescending(t => t.InsertedAt);
            }
            else
            {
                joinedQuery = joinedQuery.OrderByExtensition(request.OrderBy, request.OrderDirection);
            }

            var lstFeedBack = (await joinedQuery.ToListAsync())
                                .Select(x => new ExportExcelFeedbackModel
                                {
                                    Id = x.Id,
                                    ReferenceNumber = x.ReferenceNumber,
                                    Submitter = x.Submitter,
                                    SubmissionDate = x.InsertedAt.ToString("MM/dd/yyyy"),
                                    HappinessScale = x.Rating,
                                    FeedbackCategory = x.Category,
                                    Feedback = x.Comment,
                                    Status = x.Status,
                                })
                                .ToList();

            var filterTableResult = CommonHelper.ConvertListToDataTableWithPosition(lstFeedBack, typeof(ExcelHeaderAttribute));

            var fileDownload = new FileDownloadViewModel()
            {
                FileName = $"FeedBack_{DateTime.Now.ToString("yyyyMMdd")}.xlsx",
                FileStream = new MemoryStream()
            };

            using (var xlWorkbook = new XLWorkbook())
            {
                xlWorkbook.Worksheets.Add(filterTableResult, "FeedBack");

                xlWorkbook.SaveAs(fileDownload.FileStream);
                fileDownload.FileStream.Position = 0;
            }

            var result = new ExportExcelFeedbackViewModel
            {
                FileName = fileDownload.FileName,
                FileStream = fileDownload.FileStream
            };

            return result;
        }

        public async Task<bool> ReviewInFeedbackAsync(ReviewInFeedbackCommand request)
        {
            var lstFeedbackNeedReview = request.LstFeedback.Where(x => x.IsReview).Select(x => x.Id).ToList();

            var lstFeedback = await _unitOfWork.FeedbackRepository.GetQuery()
                                 .Where(x => lstFeedbackNeedReview.Contains(x.Id))
                                 .ToListAsync();

            if (lstFeedback.Any())
                foreach (var item in lstFeedback)
                {
                    item.Status = Constant.FeedbackConstant.Reviewed;

                    _unitOfWork.FeedbackRepository.Update(item);
                }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<int> GetNotificationFeedbackAsync(GetNotificationFeedbackCommand request)
        {
            var result = await _unitOfWork.FeedbackRepository.GetQuery()
                            .CountAsync(x => x.Status == Constant.FeedbackConstant.PendingForReview);

            return result;
        }

        private void SendEmailNotification(List<string> receiverEmails, Feedback feedback)
        {
            var emailContent = @"<p>Dear {0},</p>
                                <p>You recently gave us helpful feedback about UAUC. Your feedback details as below:</p>
                                <table>
                                    <tbody>
                                        <tr>
                                            <th style='background-color: #d9d9d9; text-align: center;'>Happiness Scale</th>
                                            <th style='background-color: #d9d9d9; text-align: center;'>Feedback Category</th>
                                            <th style='background-color: #d9d9d9; text-align: center; width:400px'>Feedback</th>
                                        </tr>
                                        <tr>
                                            <td style='text-align: center;'>{1}</td>
                                            <td style='text-align: center;'>{2}</td>
                                            <td style='text-align: center; width:400px'>{3}</td>
                                        </tr>
                                    </tbody>
                                </table>
                                <p>We appreciate your assistance in making UAUC better.</p>
                                <p>This is computer-generated notification, signature is not required.</p>
                                <img src='https://hsseuauc.petronas.com/api/content/images/footer-email.png'>
                                ";

            _unitOfWork.EmailQueueRepository.Add(new EmailQueue
            {
                ReceiverEmails = string.Join(";", receiverEmails),
                EmailTitle = $"UAUC_Feedback: {feedback.ReferenceNumber}",
                EmailContent = string.Format(emailContent,
                                                feedback.InsertedBy?.DisplayName ?? string.Empty,
                                                feedback.Rating,
                                                feedback.Category,
                                                feedback.Comment),
                IsBodyHtml = true,
                TrialCount = 0,
                IsDeleted = false,
            });

            _unitOfWork.SaveChanges();
        }
        private static IQueryable<Feedback> FilterByRequest(FeedbackSearchQuery request, IQueryable<Feedback> query)
        {
            if (!string.IsNullOrEmpty(request.Category))
            {
                query = query.Where(t => t.Category == request.Category);
            }

            if (!string.IsNullOrEmpty(request.ReferenceNumber))
            {
                query = query.Where(t => t.ReferenceNumber.Contains(request.ReferenceNumber));
            }

            if (request.Ratings != null && request.Ratings.Any())
            {
                query = query.Where(t => request.Ratings.Contains(t.Rating));
            }

            if (!string.IsNullOrEmpty(request.Status))
            {
                query = query.Where(t => t.Status == request.Status);
            }

            if (request.FromDate.HasValue)
            {
                query = query.Where(t => t.InsertedAt >= request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                var toDate = request.ToDate.Value.AddDays(1);
                query = query.Where(t => t.InsertedAt <= toDate);
            }

            return query;
        }
    }
}
