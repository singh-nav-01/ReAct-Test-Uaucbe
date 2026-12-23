namespace Petronas.Model.Entities
{
    public class LogRequest : EntityBase
    {
        public string Data { get; set; }
        public string Url { get; set; }
        public string Requester { get; set; }
        public string ErrorMessage { get; set; }
        public string HttpMethod { get; set; }
        public string Exception { get; set; }
    }
}
