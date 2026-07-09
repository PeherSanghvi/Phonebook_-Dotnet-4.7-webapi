using System.Configuration;
using System.Web.Http;
using Phonebook.API.Middleware;

namespace Phonebook.API.App_Start
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // ── CORS (via DelegatingHandler — no extra package needed) ────────
            config.MessageHandlers.Add(new CorsHandler());

            // ── Filters ───────────────────────────────────────────────────────
            config.Filters.Add(new GlobalExceptionFilter());

            // ── Routes ────────────────────────────────────────────────────────
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );

            // ── JSON only — remove XML formatter ─────────────────────────────
            config.Formatters.Remove(config.Formatters.XmlFormatter);
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver =
                new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver();
            config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling =
                Newtonsoft.Json.NullValueHandling.Ignore;
            config.Formatters.JsonFormatter.SerializerSettings.DateTimeZoneHandling =
                Newtonsoft.Json.DateTimeZoneHandling.Utc;
        }
    }
}
