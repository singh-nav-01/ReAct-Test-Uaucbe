using Petronas.Core.Command;
using Petronas.Core.ViewModel;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.Models.Leia;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using static Petronas.Core.Common.Constant;

namespace Petronas.Domain.Services.Impl
{
    public class LEIADashboardService : BaseService, ILEIADashboardService
    {
        private readonly IPetronasUnitOfWork _petronasUnitOfWork;
        public LEIADashboardService(ICommandProcessor commandProcessor, IPetronasUnitOfWork petronasUnitOfWork) : base(commandProcessor)
        {
            _petronasUnitOfWork = petronasUnitOfWork;
        }

        public Task<LeiaTrendingOnZetoViolationViewModel> GetLeiaTrendingOnZetoViolationAsync(
            GetLeiaTrendingOnZetoViolationCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaTrendingOnZetoViolationCommand, LeiaTrendingOnZetoViolationViewModel>(request);
        }

        public Task<LeiaTrendingOnZetoViolationLineChartViewModel> GetLeiaTrendingOnZetoViolationLineChartAsync(
            GetLeiaTrendingOnZetoViolationLineChartCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaTrendingOnZetoViolationLineChartCommand,
                    LeiaTrendingOnZetoViolationLineChartViewModel>(request);
        }

        public Task<LeiaHighlightRiskActivityViewModel> GetLeiaHighlightRiskActivityAsync(
            GetLeiaHighlightRiskActivityCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaHighlightRiskActivityCommand, LeiaHighlightRiskActivityViewModel>(request);
        }

        public Task<LeiaHighlightRiskActivityLineChartViewModel> GetLeiaHighlightRiskActivityLineChartAsync(
            GetLeiaHighlightRiskActivityLineChartCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaHighlightRiskActivityLineChartCommand,
                    LeiaHighlightRiskActivityLineChartViewModel>(request);
        }

        public Task<LeiaPotentialIncidentViewModel> GetLeiaPotentialIncidentAsync(
            GetLeiaPotentialIncidentCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaPotentialIncidentCommand, LeiaPotentialIncidentViewModel>(request);
        }

        public Task<LeiaPotentialIncidentLineChartViewModel> GetLeiaPotentialIncidentLineChartAsync(
            GetLeiaPotentialIncidentLineChartCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaPotentialIncidentLineChartCommand, LeiaPotentialIncidentLineChartViewModel>(
                    request);
        }

        public Task<LeiaTrendingHighlightOfIncidentViewModel> GetLeiaTrendingHighlightOfIncidentAsync(
            GetLeiaTrendingHighlightOfIncidentCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaTrendingHighlightOfIncidentCommand, LeiaTrendingHighlightOfIncidentViewModel>(
                    request);
        }

        public Task<LeiaReportSubmissionAnalysisViewModel> GetLeiaReportSubmissionAnalysisAsync(
            GetLeiaReportSubmissionAnalysisCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaReportSubmissionAnalysisCommand, LeiaReportSubmissionAnalysisViewModel>(request);
        }

        public Task<LeiaReportSubmissionAnalysisLineChartViewModel> GetLeiaReportSubmissionAnalysisLineChartAsync(
            GetLeiaReportSubmissionAnalysisLineChartCommand request)
        {
            return commandProcessor
                .ProcessAsync<GetLeiaReportSubmissionAnalysisLineChartCommand,
                    LeiaReportSubmissionAnalysisLineChartViewModel>(request);
        }

        public async Task<AppResult<LeiaReportModel>> GetLeiaData(LeiaDashboardBaseCommand request)
        {
            Guid? opuId = null;
            Guid? locationId = null;
            Guid? buId = null;
            if (!string.IsNullOrEmpty(request.Opu))
            {
                opuId = await _petronasUnitOfWork.MDEnterpriseRepository.GetQuery(t => t.Name == request.Opu || t.AcronymName == request.Opu).Select(t => t.Id).FirstOrDefaultAsync();
                if (opuId == Guid.Empty)
                {
                    return AppResult<LeiaReportModel>.Fail("Opu not found");
                }
                if (!string.IsNullOrEmpty(request.Location))
                {
                    locationId = await _petronasUnitOfWork.MDLocationRepository.GetQuery(t => t.MDEnterpriseId == opuId && (t.Name == request.Location || t.AcronymName == request.Location)).Select(t => t.Id).FirstOrDefaultAsync();
                    if (locationId == Guid.Empty)
                    {
                        return AppResult<LeiaReportModel>.Fail("Location not found");
                    }
                }
            }
            else { buId = new Guid("1DA1CDCE-DD0F-4237-BB7F-AADF39BD65D0"); }

            var trendingOnZeto = await GetLeiaTrendingOnZetoViolationAsync(new GetLeiaTrendingOnZetoViolationCommand
            {
                EndDate = request.EndDate,
                BuId = buId,
                TabName = UAUCInsight.TabName.BU,
                OpuId = opuId,
                LocationId = locationId,
            });
            var highLight = await GetLeiaHighlightRiskActivityAsync(new GetLeiaHighlightRiskActivityCommand
            {
                EndDate = request.EndDate,
                BuId = buId,
                TabName = UAUCInsight.TabName.BU,
                OpuId = opuId,
                LocationId = locationId,
            });
            var potential = await GetLeiaPotentialIncidentAsync(new GetLeiaPotentialIncidentCommand
            {
                EndDate = request.EndDate,
                BuId = buId,
                TabName = UAUCInsight.TabName.BU,
                OpuId = opuId,
                LocationId = locationId,
            });
            var trendingIncident = await GetLeiaTrendingHighlightOfIncidentAsync(
                new GetLeiaTrendingHighlightOfIncidentCommand()
                {
                    EndDate = request.EndDate,
                    BuId = buId,
                    TabName = UAUCInsight.TabName.BU,
                    OpuId = opuId,
                    LocationId = locationId,
                });



            var potentialCard = new LeiaCard()
            {
                CardPosition = 1,
                CardContent = new List<LeiaCardContent>()
                {
                    new LeiaCardContent()
                    {
                        Sequence = 1,
                        CardTitle = "Risk of Incidents",
                        CardColor = potential?.Type == LeiaDashboard.Increase  && potential.Value > 0
                            ? LeiaDashboard.Color.Yellow
                            : LeiaDashboard.Color.Green,
                        CardText = CardPotentialText(potential)
                    }
                }
            };

            var trendingOnZetoCard = new LeiaCard()
            {
                CardPosition = 2,
                CardContent = new List<LeiaCardContent>()
                {
                    new LeiaCardContent()
                    {
                        Sequence = 1,
                        CardTitle = "Trending on Zeto Violation",
                        CardColor = trendingOnZeto?.Type == LeiaDashboard.Increase && trendingOnZeto.Value > 0
                            ? LeiaDashboard.Color.Yellow
                            : LeiaDashboard.Color.Green,
                        CardText = CardTrendingOnZetoText(trendingOnZeto)
                    }
                }
            };

            var lastCard = new LeiaCard()
            {
                CardPosition = 3,
                CardContent = new List<LeiaCardContent>()
                {
                    new LeiaCardContent()
                    {
                        Sequence = 1,
                        CardTitle = "Highlight Risk Activity",
                        CardColor = highLight?.Type == LeiaDashboard.Increase && highLight.Value > 0
                            ? LeiaDashboard.Color.Yellow
                            : LeiaDashboard.Color.Green,
                        CardText = CardHighLightText(highLight)
                    },
                    //new LeiaCardContent()
                    //{
                    //    Sequence = 2,
                    //    CardTitle = "Report Submission Analysis",
                    //    CardColor = reportSubmission != null && reportSubmission.ReportSubmissionAnalysis != null &&
                    //                reportSubmission.ReportSubmissionAnalysis.Type == LeiaDashboard.Increase
                    //        ? LeiaDashboard.Color.Green
                    //        : LeiaDashboard.Color.Yellow,
                    //    CardText = CardRepostSubmissionText(reportSubmission)
                    //},
                    new LeiaCardContent()
                    {
                        Sequence = 3,
                        CardTitle = "Information",
                        CardColor = LeiaDashboard.Color.Blue,
                        CardText = CardTrendingHighlightIncident(trendingIncident)
                    }
                }
            };

            if (opuId.HasValue && locationId.HasValue)
            {
                var reportSubmission = await GetLeiaReportSubmissionAnalysisAsync(new GetLeiaReportSubmissionAnalysisCommand
                {
                    EndDate = request.EndDate,
                    BuId = buId,
                    TabName = UAUCInsight.TabName.BU,
                    OpuId = opuId,
                    LocationId = locationId,
                });
                lastCard.CardContent.Add(new LeiaCardContent()
                {
                    Sequence = 2,
                    CardTitle = "Report Submission Analysis",
                    CardColor = reportSubmission != null && reportSubmission.ReportSubmissionAnalysis != null &&
                                    reportSubmission.ReportSubmissionAnalysis.Type == LeiaDashboard.Increase
                            ? LeiaDashboard.Color.Green
                            : LeiaDashboard.Color.Yellow,
                    CardText = CardRepostSubmissionText(reportSubmission)
                });
            }

            var endDate = request.EndDate.HasValue ? request.EndDate.Value.AddDays(1) : DateTime.Now;
            var lastUpdatedAt = await _petronasUnitOfWork.UAUCReportRepository.GetQueryAsNoTracking()
                                                    .Where(t => t.ObservationDateTime < endDate && (!locationId.HasValue || t.LocationId == locationId) && (!opuId.HasValue || t.MDEnterpriseId == opuId) && (!buId.HasValue || t.BuId == buId))
                                                    .OrderByDescending(t => t.ObservationDateTime).Select(t => t.ObservationDateTime).FirstOrDefaultAsync();

            var result = new LeiaReportModel
            {
                ReportingDateTimeStamp = lastUpdatedAt,
                Card = new List<LeiaCard> { potentialCard, trendingOnZetoCard, lastCard }
            };

            return AppResult<LeiaReportModel>.Ok(result);
        }
        private string CardPotentialText(LeiaPotentialIncidentViewModel potential)
        {
            if (string.IsNullOrEmpty(potential?.Type) || potential.Value == 0)
            {
                return "<b>No significant issues for the past 2 weeks based on the UAUC submitted.</b>";
            }
            if (potential.Type == LeiaDashboard.Increase)
            {
                return
                    $"<b>{potential.Name}</b> issue is increasing by <b>{potential.Value}%</b> for the past 2 weeks. <b>Please conduct intervention to arrest this issue.</b>";
            }
            return
                $"<b>{potential.Name}</b> issue is decreasing by <b>{potential.Value}%</b> for the past 2 weeks. <b>Keep up the good job!</b>";
        }
        private string CardTrendingOnZetoText(LeiaTrendingOnZetoViolationViewModel model)
        {
            if (string.IsNullOrEmpty(model?.Type) || model.Value == 0)
            {
                return "<b>No significant issues for the past 2 weeks based on the UAUC submitted.</b>";
            }
            if (model.Type == LeiaDashboard.Increase)
            {
                return
                    $"<b>{model.Name}</b> Zeto Violation related to <b>{model.Category}</b> categories has increased by <b>{model.Value}%</b> for the past 2 weeks. <b>Please conduct intervention to arrest this issue.</b>";
            }
            return
                $"<b>{model.Name}</b> Zeto Violation related to <b>{model.Category}</b> categories has decreased by <b>{model.Value}%</b> for the past 2 weeks. <b>Keep up the good job!</b>";
        }
        private string CardHighLightText(LeiaHighlightRiskActivityViewModel model)
        {
            if (string.IsNullOrEmpty(model?.Type) || model.Value == 0)
            {
                return "<b>No significant issues for the past 2 weeks based on the UAUC submitted.</b>";
            }
            if (model.Type == LeiaDashboard.Increase)
            {
                return
                    $"<b>{model.Name}</b> activity was the highest unsafe act with an increment of <b>{model.Value}%</b> for the past 2 weeks. Most non-compliances are related to <b>{model.Category}</b> and done by <b>{model.ActivityPerformedBy}</b> of Petronas. <b>Please conduct strategic intervention to arrest this issue.</b>";
            }
            return
                $"<b>{model.Name}</b> activity was the lowest unsafe act with an increment of <b>{model.Value}%</b> for the past 2 weeks. Most non-compliances are related to <b>{model.Category}</b> and done by <b>{model.ActivityPerformedBy}</b> of Petronas. <b>Keep up the Good Job!</b>";
        }

        private string CardRepostSubmissionText(LeiaReportSubmissionAnalysisViewModel model)
        {
            var total = model?.TotalSubmitByObservation ?? "0";
            if (model is null || model.ReportSubmissionAnalysis is null ||
                string.IsNullOrEmpty(model.ReportSubmissionAnalysis.Type))
            {
                return
                    $"<b>Please conduct more hazard hunting at your workplace. Your total submission for this month is {total}</b> ";
            }

            if (model.ReportSubmissionAnalysis.Type == LeiaDashboard.Increase)
            {
                return
                    $"Your UAUC report submission has increased for <b>{model.ReportSubmissionAnalysis.Value}%</b> for the past 2 weeks.  <b>Congratulations! Keep up the intervention effort to make our workplace safer.</b> <b>Your total submission for this month is {total}</b>";
            }
            return
                $"Your UAUC report submission has decreased to <b>{model.ReportSubmissionAnalysis.Value}%</b> for the past 2 weeks.  <b>Please conduct more hazard hunting at your workplace.</b> <b>Your total submission for this month is {total}</b>";
        }
        private string CardTrendingHighlightIncident(LeiaTrendingHighlightOfIncidentViewModel model)
        {
            if (model is null || model.Value == 0)
            {
                return $"<b>There is no data available on the same period last year.</b> ";
            }
            return
                $"In year <b>{model.StartDate.Split('/')[2]}%</b> from <b>{model.StartDate} - {model.EndDate}</b>, highest potential injurious category is related to  <b>{model.Category}</b>. <b>Do keep an eye on this issue.</b>";
        }
    }
}
