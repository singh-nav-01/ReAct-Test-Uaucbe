using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.StatisticDashboard
{
    [DataContract]
    public class UAUCSODonutChartByStatusViewModel
    {
        //public UAUCSODonutChartByStatusViewModel()
        //{
        //    Items = new List<UAUCSODonutChartByStatusModel>();
        //}
        //[DataMember(Name = "total")]
        //public int Total { get; set; }

        //[DataMember(Name = "items")]
        //public List<UAUCSODonutChartByStatusModel> Items { get; set; }

        [DataMember(Name = "name")]
        public string Name { get; set; }

        [DataMember(Name = "color")]
        public string Color { get; set; }

        [DataMember(Name = "y")]
        public int Value { get; set; }
        [DataMember(Name = "title")]
        public string Title { get; set; }
    }

    //[DataContract]
    //public class UAUCSODonutChartByStatusModel
    //{
    //    [DataMember(Name = "name")]
    //    public string Name { get; set; }

    //    [DataMember(Name = "color")]
    //    public string Color { get; set; }

    //    [DataMember(Name = "y")]
    //    public int Value { get; set; }
    //}
}
