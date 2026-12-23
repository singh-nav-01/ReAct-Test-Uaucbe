namespace Petronas.Domain.Commands.Feedback
{
    public class FeedbackCreateCommand
    {
        public string Comment { get; set; }
        public string Type { get; set; }
        public int Rating { get; set; }
    }
}
