using Petronas.Core.Common;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    public class StopWorkItemViewModel : BaseDataTableViewModel
    {
        public string Level { get; set; }

        [DataMember(Name = "level")]
        public string LevelDisplay
        {
            get
            {
                if (!string.IsNullOrEmpty(this.Level))
                {
                    if (this.Level.Contains("Level 1"))
                    {
                        return Constant.UAUCInsight.StopWorkLevel.Level1;
                    }
                    else if (this.Level.Contains("Level 2"))
                    {
                        return Constant.UAUCInsight.StopWorkLevel.Level2;
                    }
                    else if (this.Level.Contains("Level 3"))
                    {
                        return Constant.UAUCInsight.StopWorkLevel.Level3;
                    }
                }

                return null;
            }
        }

        [DataMember(Name = "swaCategory")]
        public string SWACategory { get; set; }

        public bool? PtwRelated { get; set; }

        [DataMember(Name = "ptwRelated")]
        public bool PtwRelatedDisplay
        {
            get
            {
                return PtwRelated == true ? true : false;
            }
        }
    }
}
