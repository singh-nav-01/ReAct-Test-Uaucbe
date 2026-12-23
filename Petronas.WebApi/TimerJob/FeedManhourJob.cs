using Newtonsoft.Json;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Data;
using Petronas.Data.Infrastructure;
using Petronas.Domain.Commands;
using Petronas.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Petronas.WebApi.TimerJob
{
    public interface IFeedManhourJob
    {
        Task RunAsync();
    }

    public class FeedManhourJob : IFeedManhourJob
    {
        public async Task RunAsync()
        {
            var client = new HttpClient();
            var unitOfWork = new PetronasUnitOfWork(null, new PetronasDbContext(), null);
            try
            {
                // Feed data from UHSSE
                client.BaseAddress = new Uri(CommonHelper.GetAppSetting(Constant.Configuration.HseRootUrl));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var responseUHSSE = await client.GetAsync("api/ManHours/Feed"); // ToDo: Change Endpoint
                if (responseUHSSE.IsSuccessStatusCode)
                {
                    var textResponse = await responseUHSSE.Content.ReadAsStringAsync();
                    var request = new SyncIncidentCommand()
                    {
                        Incidents = JsonConvert.DeserializeObject<List<IncidentServiceModel>>(textResponse)
                    };

                    if (!request.Incidents.Any())
                    {
                        Console.WriteLine("Don't have incident record to migrate");
                    }

                    Console.WriteLine("request.Incidents.Count = " + request.Incidents.Count);
                    // Insert data => ...
                }
                else
                {
                    Console.WriteLine("Call API get Incident record error!");
                }

                // Feed data from UHSSE
                client.BaseAddress = new Uri(CommonHelper.GetAppSetting(Constant.Configuration.MarsRootUrl));
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                var responseMars = await client.GetAsync("api/ManHours/Feed"); // ToDo: Change Endpoint
                if (responseMars.IsSuccessStatusCode)
                {
                    var textResponse = await responseMars.Content.ReadAsStringAsync();
                    var request = new SyncIncidentCommand()
                    {
                        Incidents = JsonConvert.DeserializeObject<List<IncidentServiceModel>>(textResponse)
                    };

                    if (!request.Incidents.Any())
                    {
                        Console.WriteLine("Don't have incident record to migrate");
                    }

                    Console.WriteLine("request.Incidents.Count = " + request.Incidents.Count);
                    // Insert data => ...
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
            finally
            {
                client.Dispose();
                unitOfWork.Dispose();
            }
        }
    }
}
