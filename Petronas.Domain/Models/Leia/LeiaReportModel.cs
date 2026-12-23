using System;
using System.Collections.Generic;
using Petronas.Core.Common;

namespace Petronas.Domain.Models.Leia
{
    public class LeiaCardContent
    {
        public int Sequence { get; set; }
        public string CardTitle { get; set; }

        public string CardType
        {
            get
            {
                switch (CardColor)
                {
                    case Constant.LeiaDashboard.Color.Green:
                        return Constant.LeiaDashboard.CardType.Check;
                    case Constant.LeiaDashboard.Color.Yellow:
                        return Constant.LeiaDashboard.CardType.Warning;
                    default:
                        return Constant.LeiaDashboard.CardType.Info;
                }
            }
        }

        public string CardColor { get; set; }
        public string CardText { get; set; }
    }

    public class LeiaCard
    {
        public int CardPosition { get; set; }
        public List<LeiaCardContent> CardContent { get; set; }
    }

    public class LeiaReportModel
    {
        public DateTime? ReportingDateTimeStamp { get; set; }
        public List<LeiaCard> Card { get; set; }
    }
}
