using System.Net.Http;
using System.Threading;
using System.Web.Http;
using Phonebook.API.Data;
using Phonebook.API.DTOs;
using Phonebook.API.Helpers;
using Phonebook.API.Middleware;
using Phonebook.API.Services;

namespace Phonebook.API.Controllers
{
    [RoutePrefix("api/auth")]
    public class AuthController : ApiController
    {
        // ── POST api/auth/register ────────────────────────────────────────────

        [HttpPost]
        [Route("register")]
        public IHttpActionResult Register([FromBody] RegisterRequest req)
        {
            if (!ModelState.IsValid)
                return ResponseMessage(
                    ModelStateHelper.BuildValidationErrorResponse(Request, ModelState));

            using (var db = new PhonebookContext())
            {
                var service = new AuthService(db);
                var result  = service.Register(req);   // throws on conflict
                return Created($"api/auth/me", result);
            }
        }

        // ── POST api/auth/login ───────────────────────────────────────────────

        [HttpPost]
        [Route("login")]
        public IHttpActionResult Login([FromBody] LoginRequest req)
        {
            if (!ModelState.IsValid)
                return ResponseMessage(
                    ModelStateHelper.BuildValidationErrorResponse(Request, ModelState));

            using (var db = new PhonebookContext())
            {
                var service = new AuthService(db);
                var result  = service.Login(req);      // throws on bad credentials
                return Ok(result);
            }
        }

        // ── GET api/auth/me ───────────────────────────────────────────────────

        [HttpGet]
        [Route("me")]
        [JwtAuthFilter]
        public IHttpActionResult GetMe()
        {
            var username = Thread.CurrentPrincipal?.Identity?.Name;

            using (var db = new PhonebookContext())
            {
                var service = new AuthService(db);
                var user    = service.GetByUsername(username);

                if (user == null)
                    return Unauthorized();

                return Ok(AuthService.MapToDto(user));
            }
        }
    }
}
