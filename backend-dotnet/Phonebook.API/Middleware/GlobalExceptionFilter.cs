using System;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;
using Newtonsoft.Json;

namespace Phonebook.API.Middleware
{
    /// <summary>
    /// Catches any unhandled exception thrown by a controller action and returns
    /// a structured JSON error response instead of the default HTML error page.
    /// </summary>
    public class GlobalExceptionFilter : ExceptionFilterAttribute
    {
        public override void OnException(HttpActionExecutedContext context)
        {
            var ex = context.Exception;

            HttpStatusCode statusCode;
            string         message;

            switch (ex)
            {
                case UnauthorizedAccessException _:
                    statusCode = HttpStatusCode.Unauthorized;
                    message    = ex.Message;
                    break;

                case ArgumentException _:
                    statusCode = HttpStatusCode.BadRequest;
                    message    = ex.Message;
                    break;

                case InvalidOperationException ioe
                    when ioe.Message.StartsWith("409:"):
                    statusCode = HttpStatusCode.Conflict;
                    message    = ioe.Message.Substring(4).Trim();
                    break;

                case InvalidOperationException ioe
                    when ioe.Message.StartsWith("404:"):
                    statusCode = HttpStatusCode.NotFound;
                    message    = ioe.Message.Substring(4).Trim();
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
#if DEBUG
                    message    = ex.GetType().Name + ": " + ex.Message
                                 + (ex.InnerException != null
                                    ? " | Inner: " + ex.InnerException.Message
                                    : "");
#else
                    message    = "An unexpected error occurred. Please try again later.";
#endif
                    break;
            }

            var body = new
            {
                success = false,
                message = message,
            };

            var response = context.Request.CreateResponse(statusCode);
            response.Content = new StringContent(
                JsonConvert.SerializeObject(body),
                System.Text.Encoding.UTF8,
                "application/json");

            context.Response = response;
        }
    }
}
