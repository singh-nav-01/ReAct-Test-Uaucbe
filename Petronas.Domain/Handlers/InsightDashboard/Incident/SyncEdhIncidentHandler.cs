using Newtonsoft.Json;
using Petronas.Core.Command;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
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
    public class SyncEdhIncidentHandler : BaseHandler, ICommandHandler<SyncEdhIncidentCommand, int>
    {
        public SyncEdhIncidentHandler(IPetronasUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public async Task<int> ExecuteAsync(SyncEdhIncidentCommand request)
        {
            var client = new HttpClient();
            try
            {
                var token = await GetEDHToken();
                if (string.IsNullOrEmpty(token))
                {
                    Console.WriteLine("Cannot get Token");
                    return 0;
                }

                var toDate = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                var from = DateTime.Today.AddMonths(-6);
                var fromDate = from.ToString("yyyy-MM-dd");
                var ocpApimSubscriptionKey = CommonHelper.GetAppSetting(Constant.Configuration.EDHSubscriptionKey);

                client.BaseAddress = new Uri(request.IntegrationRootUrl);
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("multipart/form-data"));
                client.DefaultRequestHeaders.Add("Authorization", token);
                client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", ocpApimSubscriptionKey);

                // define all list Incident data
                var incidentDatas = new List<EdhIncidentModel>();

                var incidentUrl = $"{request.IntegrationRootUrl}?startinserteddate={fromDate}&endinserteddate={toDate}";
                while (!string.IsNullOrEmpty(incidentUrl))
                {
                    var response = await client.GetAsync(incidentUrl);
                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine("Call API get Incident record error!");
                        break;
                    }

                    var textResponse = await response.Content.ReadAsStringAsync();
                    var responseObject = JsonConvert.DeserializeObject<EdhModel>(textResponse);
                    if (responseObject != null)
                    {
                        if (responseObject.Data != null && responseObject.Data.OPUs.Any())
                        {
                            var incidentDatasCurentPage = responseObject.Data.OPUs.SelectMany(o =>
                                    o.Locations.SelectMany(l => l.Incidents
                                        .Select(i => new EdhIncidentModel()
                                        {
                                            Id = i.Id,
                                            IncidentNo = i.IncidentNo,
                                            IncidentTitle = i.IncidentTitle,
                                            IncidentDescription = i.IncidentDescription,
                                            IncidentDateTime = i.IncidentDateTime,
                                            LocationName = l.Name,
                                            LocationAcronymName = l.AcronymName,
                                            OpuName = o.Name,
                                            OpuAcronymName = o.AcronymName,
                                            IncidentTypes = i.Investigations.SelectMany(inv =>
                                                inv.InvestigationIncidentTypes
                                                    .Where(invt =>
                                                        invt.IncidentType != null &&
                                                        !string.IsNullOrEmpty(invt.IncidentType.Name))
                                                    .Select(invt => invt.IncidentType.Name)).Distinct(),
                                            Status = i.Status,
                                        })))
                                .ToList();
                            incidentDatas.AddRange(incidentDatasCurentPage);
                        }

                        if (responseObject.Paging != null && !string.IsNullOrEmpty(responseObject.Paging.Next))
                            incidentUrl = responseObject.Paging.Next;
                        else
                            incidentUrl = string.Empty;
                    }
                }

                if (!incidentDatas.Any())
                {
                    Console.WriteLine("Don't have Incident data from EHD!");
                    return 0;
                }

                //unitOfWork.DataContext.Database.ExecuteSqlCommand($"DELETE FROM [UAUCIncident] WHERE Source = '{DalConstant.UAUCInsightSource.EDH}'");

                var existingData = unitOfWork.UAUCIncidentRepository
                    .GetQuery(t => t.Source == DalConstant.UAUCInsightSource.EDH).ToList();
                foreach (var incidentData in incidentDatas)
                {
                    var incident = existingData.FirstOrDefault(t => t.Id == incidentData.Id);
                    if (incident == null)
                    {
                        incident = new UAUCIncident()
                        {
                            Id = incidentData.Id,
                        };
                        unitOfWork.UAUCIncidentRepository.Add(incident);
                    }
                    else
                    {
                        unitOfWork.UAUCIncidentRepository.Update(incident);
                    }

                    incident.IncidentNo = incidentData.IncidentNo;
                    incident.IncidentTitle = incidentData.IncidentTitle;
                    incident.IncidentDescription = incidentData.IncidentDescription;
                    incident.IncidentDateTime = incidentData.IncidentDateTime;
                    incident.IncidentType = string.Join(",", incidentData.IncidentTypes);
                    incident.LocationName = !string.IsNullOrEmpty(incidentData.LocationAcronymName)
                        ? incidentData.LocationAcronymName
                        : incidentData.LocationName;
                    incident.OpuName = !string.IsNullOrEmpty(incidentData.OpuAcronymName)
                        ? incidentData.OpuAcronymName
                        : incidentData.OpuName;
                    incident.Status = incidentData.Status;
                    incident.Source = DalConstant.UAUCInsightSource.EDH;
                }

                int countIncidentUpdated = await unitOfWork.SaveChangesAsync();
                Console.WriteLine("countIncidentUpdated from EHD = " + countIncidentUpdated);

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

        private async Task<string> GetEDHToken()
        {
            var edhTokenUrl = CommonHelper.GetAppSetting(Constant.Configuration.EDHTokenUrl);
            var edhTenantId = CommonHelper.GetAppSetting(Constant.Configuration.EDHTenantId);
            var edhTokenFullUrl = edhTokenUrl.Replace("{edhTenantId}", edhTenantId);
            var httpClient = new HttpClient()
            {
                BaseAddress = new Uri(edhTokenFullUrl)
            };

            var contents = new List<KeyValuePair<string, string>>();
            contents.Add(new KeyValuePair<string, string>("grant_type", "client_credentials"));
            contents.Add(new KeyValuePair<string, string>("client_id", CommonHelper.GetAppSetting(Constant.Configuration.EDHClientId)));
            contents.Add(new KeyValuePair<string, string>("client_secret", CommonHelper.GetAppSetting(Constant.Configuration.EDHClientSecret)));
            contents.Add(new KeyValuePair<string, string>("scope", CommonHelper.GetAppSetting(Constant.Configuration.EDHScope)));

            // Get http response message.
            var httpResponseMessage = await httpClient.PostAsync("", new FormUrlEncodedContent(contents));

            if (httpResponseMessage == null || !httpResponseMessage.IsSuccessStatusCode)
                return null;

            var httpResponseContent = httpResponseMessage.Content;
            if (httpResponseContent == null)
                return null;

            var authenticationResult = await httpResponseContent.ReadAsAsync<EdhAuthenModel>();
            if (authenticationResult == null)
                return null;

            return authenticationResult.Type + " " + authenticationResult.AccessToken;
        }
    }
}