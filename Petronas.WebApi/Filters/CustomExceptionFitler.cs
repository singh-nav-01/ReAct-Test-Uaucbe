using Petronas.Core.Helpers;
using System.Data.Entity.Validation;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http.Filters;

public class CustomExceptionFitler : ExceptionFilterAttribute
{
    public override void OnException(HttpActionExecutedContext context)
    {
        LoggerHelper.WriteError(context.Exception);
        var exception = context.Exception;
        var detail = exception != null && exception.StackTrace != null ? exception.StackTrace.Replace("\\", "") : string.Empty;
        if (exception is DbEntityValidationException dbValidationException)
        {
            detail = string.Join(", ",
                dbValidationException.EntityValidationErrors.SelectMany(t =>
                    t.ValidationErrors.Select(e => e.ErrorMessage)));
        }

        var errorObject = new
        {
            Message = $"{HttpUtility.HtmlEncode(StringFormatHelper.GetErrorMessage(exception))}",
            Detail = HttpUtility.HtmlEncode(detail)
        };
        context.Response = context.Request.CreateResponse(HttpStatusCode.InternalServerError, errorObject);
    }
}