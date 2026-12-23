using Microsoft.Azure.EventGrid;
using Microsoft.Azure.EventGrid.Models;
using Petronas.Core.Common;
using Petronas.Core.Helpers;
using Petronas.Model.Entities.Workflow;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Petronas.Data.Infrastructure
{
    public class EventGridLogRepository : RepositoryBase<EventGridLog, PetronasDbContext>, IRepository<EventGridLog>
    {
        private readonly IUserIdentity _currentUser;

        public EventGridLogRepository(PetronasDbContext dataContext, IUserIdentity currentUser)
            : base(dataContext)
        {
            _currentUser = currentUser;
        }

        protected override Guid CurrentUserId => _currentUser.UserId;

        protected override string CurrentUserName => _currentUser.UserName;

        /// <summary>
        ///  Send data to Azure EventGrid
        /// </summary>
        /// <param name="listEntity">List of EventGridLog</param>
        public async Task SendToAzureEventGrid(List<EventGridLog> listEntity)
        {
            //get setting
            var isIntegrated = false;
            var isIntegratedText = CommonHelper.GetAppSetting(Constant.Configuration.EvenGridSetting.EventGridIsIntegrated);

            if (!string.IsNullOrEmpty(isIntegratedText))
            {
                isIntegrated = bool.Parse(isIntegratedText);
            }

            //if no integrated with Azure Event Grid, just insert into queue table
            if (!isIntegrated)
            {
                Add(listEntity);
                return;
            }

            //push to Azure Event Grid
            try
            {
                await PushToAzureEventGrid(listEntity);
                Delete(listEntity);
            }
            catch (Exception e)
            {
                //insert into queue table if failed to push to Azure Event Grid
                Add(listEntity);
            }
        }

        private Task PushToAzureEventGrid(List<EventGridLog> listEntity)
        {
            var topicEndpoint = CommonHelper.GetAppSetting(Constant.Configuration.EvenGridSetting.EventGridTopicEndpoint);
            var topicKey = CommonHelper.GetAppSetting(Constant.Configuration.EvenGridSetting.EventGridTopicKey);

            //set event grid topic
            var topicHostname = new Uri(topicEndpoint).Host;
            var topicCredentials = new TopicCredentials(topicKey);
            var client = new EventGridClient(topicCredentials);

            //set event data
            var lstEventGrid = new List<EventGridEvent>();
            foreach (var task in listEntity)
            {
                //add into event grid
                var eventGridEvent = new EventGridEvent
                {
                    Id = task.Id.ToString(),
                    Subject = task.Subject,
                    EventType = task.EventType,
                    Data = task.Data,
                    EventTime = DateTime.Now,
                    DataVersion = "1.0"
                };
                lstEventGrid.Add(eventGridEvent);
            }

            //publish event
            //client.PublishEventsAsync(topicHostname, lstEventGrid).GetAwaiter().GetResult();
            return client.PublishEventsAsync(topicHostname, lstEventGrid);
        }

    }
}
