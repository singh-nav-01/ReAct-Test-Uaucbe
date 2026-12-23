using FluentValidation.Results;
using System.Collections.Generic;
using System.Linq;

namespace Petronas.Core.ViewModel
{
    public class AppResult<T>
    {
        public T Data { get; set; }
        public bool IsSuccess { get; set; }
        public List<string> Errors { get; set; }

        public string Message { get; set; }

        public AppResult(List<string> errors)
        {
            IsSuccess = false;
            Errors = errors;
        }


        public AppResult() { }

        public static AppResult<T> Fail(string errMessage)
        {
            return new AppResult<T> { IsSuccess = false, Message = errMessage };
        }
        public static AppResult<T> Fail(List<string> errors)
        {
            return new AppResult<T> { IsSuccess = false, Errors = errors };
        }
        public static AppResult<T> Fail(IList<ValidationFailure> validationFailures)
        {
            return new AppResult<T> { IsSuccess = false, Errors = validationFailures.Select(t => $"{t.PropertyName}: {t.ErrorMessage}").ToList() };
        }
        public static AppResult<T> Ok(T data)
        {
            return new AppResult<T> { IsSuccess = true, Data = data };
        }
        public AppResult(T data)
        {
            IsSuccess = true;
            Data = data;
        }
    }
}
