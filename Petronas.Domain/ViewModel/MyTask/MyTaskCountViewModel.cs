using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel.MyTask
{
    [DataContract]
    public class MyTaskCountViewModel : BaseViewModel
    {
        /// <summary>
        /// Gets or Sets CountOverdueTask
        /// </summary>
        [DataMember(Name = "countOverdueTask")]
        public int CountOverdueTask { get; set; }

        /// <summary>
        /// Gets or Sets CountPendingTask
        /// </summary>
        [DataMember(Name = "countPendingTask")]
        public int CountPendingTask { get; set; }

        /// <summary>
        /// Gets or Sets CountAllTask
        /// </summary>
        [DataMember(Name = "countAllTask")]
        public int CountAllTask { get; set; }


        /// <summary>
        /// Gets or Sets CountInProgress on lst UAUC report and Action Item
        /// </summary>
        [DataMember(Name = "countInProgress")]
        public int CountInProgress { get; set; }
    }
}
