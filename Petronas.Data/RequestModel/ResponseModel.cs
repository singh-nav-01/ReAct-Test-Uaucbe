using System;

namespace Petronas.Data.RequestModel
{
    public class ResponseModel
    {
        public string Message { get; set; }
        public object Data { get; set; }

        public bool Succeeded { get; set; }

        public bool IsLastPage { get; set; }

        public ResponseModel()
        {
            Succeeded = true;
        }

        public ResponseModel(Exception exception)
        {
            var innerEx = exception;
            while (innerEx.InnerException != null)
            {
                innerEx = innerEx.InnerException;
            }

            Message = innerEx.Message;
            Succeeded = false;
        }

        public ResponseModel SetMessage(string message)
        {
            Message = message;
            return this;
        }
    }
}
