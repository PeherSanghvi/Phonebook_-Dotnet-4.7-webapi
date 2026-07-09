using System;
using System.Configuration;
using System.Web.Http;

namespace Phonebook.API.Controllers
{
    [RoutePrefix("api/health")]
    public class HealthController : ApiController
    {
        // ── GET api/health ────────────────────────────────────────────────────

        [HttpGet]
        [Route("")]
        public IHttpActionResult Get()
        {
            return Ok(new
            {
                status    = "healthy",
                app       = ConfigurationManager.AppSettings["AppName"]    ?? "Phonebook API",
                version   = ConfigurationManager.AppSettings["AppVersion"] ?? "1.0.0",
                timestamp = DateTime.UtcNow,
            });
        }
    }
}
