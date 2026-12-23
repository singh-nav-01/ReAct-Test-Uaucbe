namespace Petronas.Domain.Commands.UAUC
{
    public class NotificationListingCommand : SearchCommand
    {
        public string ReportHazardClassification { get; set; }
        public string ReportCurrentStatus { get; set; }
    }
}
