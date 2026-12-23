using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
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

namespace Petronas.WebApi.TimerJob
{
    public interface IFeedIncidentJob
    {
        Task RunAsync();
    }

    public class FeedIncidentJob : IFeedIncidentJob
    {
        public async Task RunAsync()
        {
            try
            {
                var client = new HttpClient();
                client.BaseAddress = new Uri(CommonHelper.GetAppSetting(Constant.Configuration.IMRootUrl));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var response = await client.GetAsync("api/Incident/Feed"); // ToDo: API Endpoint
                if (response.IsSuccessStatusCode)
                {
                    var textResponse = await response.Content.ReadAsStringAsync();
                    var request = new SyncIncidentCommand()
                    {
                        Incidents = JsonConvert.DeserializeObject<List<IncidentServiceModel>>(textResponse)
                    };

                    if (!request.Incidents.Any())
                    {
                        Console.WriteLine("Don't have incident record to migrate");
                    }

                    Console.WriteLine("request.Incidents.Count = " + request.Incidents.Count);
                    using (var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null))
                    {
                        var lstTenantIds = request.Incidents.Select(d => d.TenantId).Distinct().ToList();
                        var lstEnterpriseItems = unitOfWork.MDEnterpriseRepository.GetQuery(d => lstTenantIds.Contains(d.UhseTenantId))
                            .Select(d => new
                            {
                                Id = d.Id,
                                Name = d.Name,
                                UhseTenantId = d.UhseTenantId,
                            });

                        unitOfWork.DataContext.Database.ExecuteSqlCommand($"DELETE FROM [UAUCIncident] WHERE Source = '{DalConstant.UAUCInsightSource.IM}'"); // ToDo: remove if need
                        for (int i = 0; i < request.Incidents.Count; i++)
                        {
                            var incidentsObj = request.Incidents[i];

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
                        Console.WriteLine("countIncidentUpdated = " + countIncidentUpdated);
                    }
                }
                else
                {
                    Console.WriteLine("Call API get Incident record error!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ex = " + ex);
            }
        }
    }
}
