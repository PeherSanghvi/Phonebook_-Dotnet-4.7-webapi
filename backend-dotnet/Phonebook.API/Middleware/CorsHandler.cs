using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Phonebook.API.Middleware
{
    /// <summary>
    /// DelegatingHandler that adds CORS headers to every response and handles
    /// pre-flight OPTIONS requests without requiring the Microsoft.AspNet.WebApi.Cors package.
    /// Allowed origins are read from appSettings key "Cors:AllowedOrigins" (comma-separated).
    /// </summary>
    public class CorsHandler : DelegatingHandler
    {
        private static readonly string[] AllowedOrigins = (
            ConfigurationManager.AppSettings["Cors:AllowedOrigins"] ?? "*")
            .Split(',')
            .Select(o => o.Trim())
            .ToArray();

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // Read Origin header (it's a plain request header, not a typed property)
            IEnumerable<string> originValues;
            string origin = null;
            if (request.Headers.TryGetValues("Origin", out originValues))
                origin = originValues.FirstOrDefault();

            bool isAllowed = IsOriginAllowed(origin);

            // Handle pre-flight
            if (request.Method == HttpMethod.Options)
            {
                var preflight = new HttpResponseMessage(HttpStatusCode.OK);
                AddCorsHeaders(preflight, origin, isAllowed);
                return preflight;
            }

            var response = await base.SendAsync(request, cancellationToken);
            AddCorsHeaders(response, origin, isAllowed);
            return response;
        }

        private static bool IsOriginAllowed(string origin)
        {
            if (string.IsNullOrEmpty(origin))      return true;
            if (AllowedOrigins.Contains("*"))       return true;
            return AllowedOrigins.Contains(origin);
        }

        private static void AddCorsHeaders(
            HttpResponseMessage response, string origin, bool isAllowed)
        {
            if (!isAllowed) return;

            var h = response.Headers;
            h.Remove("Access-Control-Allow-Origin");
            h.TryAddWithoutValidation("Access-Control-Allow-Origin",
                string.IsNullOrEmpty(origin) ? "*" : origin);
            h.TryAddWithoutValidation("Access-Control-Allow-Headers",
                "Content-Type, Authorization, Accept");
            h.TryAddWithoutValidation("Access-Control-Allow-Methods",
                "GET, POST, PUT, DELETE, OPTIONS");
            h.TryAddWithoutValidation("Access-Control-Allow-Credentials", "true");
        }
    }
}
