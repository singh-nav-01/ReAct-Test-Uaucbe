using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using Petronas.Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Petronas.Domain.Handlers
{
    public class SyncUhseIncidentHandler : BaseHandler, ICommandHandler<SyncUhseIncidentCommand, int>
    {
        public SyncUhseIncidentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<int> ExecuteAsync(SyncUhseIncidentCommand request)
        {
            var client = new HttpClient();
            try
            {
                client.BaseAddress = new Uri(request.IntegrationRootUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.GetAsync("api/ImsService/List?title=test&startdate=&enddate=&tenantId=");
                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine("Call API get Incident record error!");
                    return 0;
                }

                var textResponse = await response.Content.ReadAsStringAsync();
                var incidentDatas = JsonConvert.DeserializeObject<List<IncidentServiceModel>>(textResponse);

                if (!incidentDatas.Any())
                {
                    Console.WriteLine("Don't have incident record to migrate");
                    return 0;
                }

                Console.WriteLine("incidentDatas.Count = " + incidentDatas.Count);

                var lstTenantIds = incidentDatas.Select(d => d.TenantId).Distinct().ToList();
                var lstEnterpriseItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => lstTenantIds.Contains(d.UhseTenantId))
                    .Select(d => new
                    {
                        Id = d.Id,
                        Name = d.Name,
                        UhseTenantId = d.UhseTenantId,
                    });

                unitOfWork.DataContext.Database.ExecuteSqlCommand($"DELETE FROM [UAUCIncident] WHERE Source = '{DalConstant.UAUCInsightSource.UHSEO}'");
                for (int i = 0; i < incidentDatas.Count; i++)
                {
                    var incidentsObj = incidentDatas[i];

                    var incident = new UAUCIncident()
                    {
                        Id = Guid.NewGuid(),
                        IncidentNo = incidentsObj.IncidentNo,
                        IncidentTitle = incidentsObj.IncidentTitle,
                        IncidentDescription = incidentsObj.IncidentDescription,
                        IncidentDateTime = incidentsObj.IncidentDateTime,
                        LocationName = incidentsObj.LocationName,
                        OpuName = incidentsObj.LocationRoot,
                        Status = incidentsObj.Status,
                        Source = DalConstant.UAUCInsightSource.UHSEO
                    };

                    if (incidentsObj.InvestigationList != null && incidentsObj.InvestigationList.Any())
                    {
                        incidentsObj.InvestigationList = incidentsObj.InvestigationList.OrderByDescending(d => d.ApproveDateTime);

                        // Already find latest ApprovedDateTime
                        var investigationApprovedItem = incidentsObj.InvestigationList.FirstOrDefault(d => d.Status == Constant.UAUCInsight.InvestigationStatus.InvestigationApproved);
                        if (investigationApprovedItem != null)
                        {
                            incident.IncidentType = string.Join(", ", investigationApprovedItem.TypeOfIncidents.Select(d => d.Name));
                        }
                        else
                        {
                            incident.IncidentType = string.Join(", ", incidentsObj.InvestigationList.FirstOrDefault().TypeOfIncidents.Select(d => d.Name));
                        }
                    }

                    var opuItem = lstEnterpriseItems.FirstOrDefault(d => d.UhseTenantId == incidentsObj.TenantId);
                    if (opuItem != null)
                        incident.OpuId = opuItem.Id;
                    else
                        incident.OpuId = null;

                    unitOfWork.UAUCIncidentRepository.Add(incident);
                }

                int countIncidentUpdated = unitOfWork.SaveChanges();
                Console.WriteLine("countIncidentUpdated from UhseOnline = " + countIncidentUpdated);

                return countIncidentUpdated;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
            finally
            {
                client.Dispose();
            }

            return 0;
        }
    }
}