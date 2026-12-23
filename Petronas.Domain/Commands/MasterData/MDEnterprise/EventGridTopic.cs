using System;
using System.Collections.Generic;

namespace Petronas.Domain.Commands.MasterData.MDEnterprise
{
    public class EventGridTopic
    {
        public List<EventGridTopicData> eventGridTopicData { get; set; }
    }

    public class EventGridTopicData
    {
        public string data { get; set; }
        public string eventType { get; set; }
        public string id { get; set; }
        public string subject { get; set; }
        public string dataVersion { get; set; }
        public string metadataVersion { get; set; }
        public DateTime eventTime { get; set; }
        public string topic { get; set; }
    }

}
