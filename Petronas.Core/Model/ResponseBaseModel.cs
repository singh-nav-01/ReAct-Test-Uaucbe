namespace Petronas.Core.Model
{
    public class ResponseBaseModel
    {
        public ResponseBaseModel()
        {
            status = true;
            data = new DataObject();
        }

        public int statusCode { get; set; }
        public string statusText { get; set; }
        public bool status { get; set; }
        public DataObject data { get; set; }
    }

    public class DataObject
    {
        public int total { get; set; }
        public object data { get; set; }
    }
}
