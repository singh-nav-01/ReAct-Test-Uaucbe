using Petronas.Core.Common;
using Petronas.Core.Helpers.CustomAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Petronas.Domain.ViewModel
{
    [DataContract]
    public class PotentialIncidentItemByLevelViewModel : BaseDataTableViewModel
    {
        public bool? IllnessInjury { get; set; }
        public bool? FireExplosion { get; set; }
        public bool? Lopc { get; set; }

        [DataMember(Name = "potentialIncidents")]
        public string PotentialIncidents
        {
            get
            {
                var lstType = new List<string>();
                if (IllnessInjury == true)
                    lstType.Add(Constant.UAUCInsight.PotentialIncidentCategory.IllnessInjury);
                if (FireExplosion == true)
                    lstType.Add(Constant.UAUCInsight.PotentialIncidentCategory.FireExplosion);
                if (Lopc == true)
                    lstType.Add(Constant.UAUCInsight.PotentialIncidentCategory.LossOfPrimaryContainmentFull);

                return string.Join("<hr />", lstType);
            }
        }

        private List<string> _highlightObservation;
        [DataMember(Name = "highlightObservation")]
        public List<string> HighlightObservation
        {
            get
            {
                if (_highlightObservation == null)
                {
                    _highlightObservation = new List<string>();
                    if (!string.IsNullOrEmpty(this.People))
                    {
                        _highlightObservation.AddRange(this.People.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Where(d => !string.IsNullOrEmpty(d)));
                    }
                    if (!string.IsNullOrEmpty(this.Entity))
                    {
                        _highlightObservation.AddRange(this.Entity.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Where(d => !string.IsNullOrEmpty(d)));
                    }
                    if (!string.IsNullOrEmpty(this.Issue))
                    {
                        _highlightObservation.AddRange(this.Issue.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Where(d => !string.IsNullOrEmpty(d)));
                    }
                    if (!string.IsNullOrEmpty(this.SpecLocation))
                    {
                        _highlightObservation.AddRange(this.SpecLocation.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Where(d => !string.IsNullOrEmpty(d)));
                    }
                    if (!string.IsNullOrEmpty(this.Activity))
                    {
                        _highlightObservation.AddRange(this.Activity.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries).Where(d => !string.IsNullOrEmpty(d)));
                    }
                }

                return _highlightObservation;
            }
        }

        public string People { get; set; }
        public string Entity { get; set; }
        public string Issue { get; set; }
        public string SpecLocation { get; set; }
        public string Activity { get; set; }

        private string _FireCategory;
        [DataMember(Name = "fireCategory")]
        [ExcelHeader("Fire Category", 6)]
        public string FireCategory
        {
            get
            {
                //if (string.IsNullOrEmpty(this._FireCategory))
                //    return Constant.UAUCInsight.PotentialIncidentSubCategory.Others;
                return this._FireCategory;
            }
            set
            {
                _FireCategory = value;
            }
        }

        private string _FireCauses;
        [DataMember(Name = "fireCauses")]
        [ExcelHeader("Fire Causes", 7)]
        public string FireCauses
        {
            get
            {
                //if (string.IsNullOrEmpty(this._FireCauses))
                //    return Constant.UAUCInsight.PotentialIncidentSubCategory.Others;
                return this._FireCauses;
            }
            set
            {
                _FireCauses = value;
            }
        }

        private string _LopcCategory;
        [DataMember(Name = "lopcCategory")]
        [ExcelHeader("Lopc Category", 8)]
        public string LopcCategory
        {
            get
            {
                switch (this._LopcCategory)
                {
                    case null:
                    case "":
                        return Constant.UAUCInsight.PotentialIncidentSubCategory.Others;
                    case Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.AlreadyLOPC:
                        return Constant.UAUCInsight.PotentialIncidentSubCategory.SlightLOPC;
                    case Constant.UAUCInsight.PotentialIncidentSubCategoryLOPCCategory.PotentialLOPC:
                        return Constant.UAUCInsight.PotentialIncidentSubCategory.PotentialLOPC;
                    default:
                        return this._LopcCategory;
                }
            }
            set
            {
                _LopcCategory = value;
            }
        }
    }
}
