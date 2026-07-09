using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http.ModelBinding;
using Newtonsoft.Json;

namespace Phonebook.API.Helpers
{
    public static class ModelStateHelper
    {
        /// <summary>
        /// Builds a 400 Bad Request response that lists every model-state error
        /// under a "errors" key, matching the FastAPI validation error shape.
        /// </summary>
        public static HttpResponseMessage BuildValidationErrorResponse(
            HttpRequestMessage request,
            ModelStateDictionary modelState)
        {
            var errors = modelState
                .Where(kv => kv.Value.Errors.Count > 0)
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value.Errors.Select(e => e.ErrorMessage).ToList()
                );

            var body = new
            {
                success = false,
                message = "Validation failed.",
                errors  = errors,
            };

            var response = request.CreateResponse(HttpStatusCode.BadRequest);
            response.Content = new StringContent(
                JsonConvert.SerializeObject(body),
                System.Text.Encoding.UTF8,
                "application/json");

            return response;
        }
    }
}
