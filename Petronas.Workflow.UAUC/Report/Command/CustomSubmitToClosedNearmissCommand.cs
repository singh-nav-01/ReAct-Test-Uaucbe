using Autofac;
using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Workflow.Base;
using System;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace Petronas.Workflow.UAUC.Report.Command
{
    public class CustomSubmitToClosedNearmissCommand : WorkflowStateCommandBase
    {
        public CustomSubmitToClosedNearmissCommand(IComponentContext container) : base(container)
        {
        }

        public override async Task<string> PostCommandExecution()
        {
            try
            {
                //TODO: integrate HSSE IM API to create Incident
                var report = await UnitOfWork.UAUCReportRepository.GetByIdAsync(RecordId);
                var accessKey = CommonHelper.GetAppSetting(Constant.Configuration.ImAccessKey);
                accessKey = !string.IsNullOrEmpty(accessKey) ? accessKey : "__REPLACE_ME__";
                var payload = new UaucNearMissIntegrationRequest()
                {
                    Title = report.HazardClassification,
                    Description = report.Observation,
                    DateTime = report.ObservationDateTime,
                    InsertedAt = report.InsertedAt,
                    OpuId = report.MDEnterpriseId,
                    LocationId = report.LocationImId,
                    Reporter = await UnitOfWork.UserRepository.GetQueryById(report.InsertedById).Select(t =>
                        new UaucNearMissReporterModel
                        {
                            DisplayName = t.DisplayName,
                            Email = t.Email,
                            UserName = t.UserName,
                            FirstName = t.FirstName,
                            LastName = t.LastName
                        }).FirstOrDefaultAsync(),
                    TypeOfEmergencyResponse = report.TypeOfEmergencyResponseId.HasValue
                        ? await UnitOfWork.MDTypeOfEmergencyResponseRepository
                            .GetQueryById(report.TypeOfEmergencyResponseId.Value).Select(t => t.Name)
                            .FirstOrDefaultAsync()
                        : string.Empty,
                    AccessKey = accessKey,
                    ExactLocation = report.ExactLocation
                };

                var imUrl = CommonHelper.GetAppSetting(Constant.Configuration.IMRootApiUrl);
                imUrl = !string.IsNullOrEmpty(imUrl) ? imUrl : "https://hsseim.petronas.com/webapi/";

                var response = ApiHelper.Post($"{imUrl}/api/v1/uauc-service/post-incident", payload);
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var result = JsonConvert.DeserializeObject<UaucNearMissIntegrationResponse>(jsonString);
                    if (result != null)
                    {
                        report.IncidentId = result.IncidentId;
                        report.IncidentNo = result.IncidentNo;
                        UnitOfWork.UAUCReportRepository.UpdateWithoutLog(report);
                        await UnitOfWork.SaveChangesAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                LoggerHelper.WriteError(ex.ToString());
                // ignored
            }

            return string.Empty;
        }

        public override async Task<bool> AllowedCommand()
        {
            return await UnitOfWork.UAUCReportRepository.GetQueryById(RecordId).Select(t => t.IsNearMiss)
                .FirstOrDefaultAsync();
        }

        public class UaucNearMissIntegrationRequest
        {
            public string Title { get; set; }
            public string Description { get; set; }
            public DateTime? DateTime { get; set; }
            public Guid? LocationId { get; set; }
            public Guid OpuId { get; set; }
            public UaucNearMissReporterModel Reporter { get; set; }
            public DateTime InsertedAt { get; set; }
            public string TypeOfEmergencyResponse { get; set; }
            public string AccessKey { get; set; }
            public string ExactLocation { get; set; }
        }

        public class UaucNearMissReporterModel
        {
            public string UserName { get; set; }
            public string Email { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string DisplayName { get; set; }
        }

        public class UaucNearMissIntegrationResponse
        {
            public Guid? IncidentId { get; set; }
            public string IncidentNo { get; set; }
        }
    }
}
