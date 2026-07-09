using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Phonebook.API.Helpers;

namespace Phonebook.API.Middleware
{
    /// <summary>
    /// Action filter that enforces JWT Bearer authentication.
    /// Apply [JwtAuthFilter] on any controller or action that requires a valid token.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
    public class JwtAuthFilterAttribute : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            var request = actionContext.Request;

            // Extract the raw token from "Authorization: Bearer <token>"
            var authHeader = request.Headers.Authorization;
            if (authHeader == null
                || !string.Equals(authHeader.Scheme, "Bearer",
                       StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(authHeader.Parameter))
            {
                Reject(actionContext, "Authentication token is missing or malformed.");
                return;
            }

            var username = JwtHelper.ValidateTokenAndGetUsername(authHeader.Parameter);
            if (username == null)
            {
                Reject(actionContext, "Invalid or expired token.");
                return;
            }

            // Stamp the principal so controllers can read Thread.CurrentPrincipal.Identity.Name
            var identity  = new GenericIdentity(username);
            var principal = new GenericPrincipal(identity, roles: null);
            Thread.CurrentPrincipal = principal;
            if (request.GetRequestContext() != null)
                request.GetRequestContext().Principal = principal;
        }

        private static void Reject(HttpActionContext ctx, string message)
        {
            var body = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                success = false,
                message = message,
            });

            var response = ctx.Request.CreateResponse(HttpStatusCode.Unauthorized);
            response.Content = new StringContent(
                body,
                System.Text.Encoding.UTF8,
                "application/json");
            response.Headers.WwwAuthenticate.ParseAdd("Bearer");

            ctx.Response = response;
        }
    }
}
