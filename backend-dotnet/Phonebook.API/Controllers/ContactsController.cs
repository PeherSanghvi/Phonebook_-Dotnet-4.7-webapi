using System.Net;
using System.Web.Http;
using Phonebook.API.Data;
using Phonebook.API.DTOs;
using Phonebook.API.Helpers;
using Phonebook.API.Middleware;
using Phonebook.API.Repositories;
using Phonebook.API.Services;

namespace Phonebook.API.Controllers
{
    [RoutePrefix("api/contacts")]
    [JwtAuthFilter]
    public class ContactsController : ApiController
    {
        // ── GET api/contacts?search=&letter=&page=1&per_page=10 ───────────────

        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll(
            string search   = null,
            string letter   = null,
            int    page     = 1,
            int    per_page = 10)
        {
            if (page < 1)     page     = 1;
            if (per_page < 1) per_page = 1;
            if (per_page > 100) per_page = 100;

            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var result  = service.ListContacts(page, per_page, search, letter);
                return Ok(result);
            }
        }

        // ── GET api/contacts/suggestions?q= ──────────────────────────────────

        [HttpGet]
        [Route("suggestions")]
        public IHttpActionResult GetSuggestions(string q = null)
        {
            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var result  = service.GetSuggestions(q);
                return Ok(result);
            }
        }

        // ── GET api/contacts/{id} ─────────────────────────────────────────────

        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var contact = service.GetContact(id);   // throws 404 if not found

                return Ok(new DTOs.ContactResponse
                {
                    Success = true,
                    Message = "Contact retrieved successfully",
                    Data    = ContactService.MapToDto(contact),
                });
            }
        }

        // ── POST api/contacts ─────────────────────────────────────────────────

        [HttpPost]
        [Route("")]
        public IHttpActionResult Create([FromBody] ContactCreateRequest req)
        {
            if (!ModelState.IsValid)
                return ResponseMessage(
                    ModelStateHelper.BuildValidationErrorResponse(Request, ModelState));

            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var result  = service.CreateContact(req);
                return Content(HttpStatusCode.Created, result);
            }
        }

        // ── PUT api/contacts/{id} ─────────────────────────────────────────────

        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Update(int id, [FromBody] ContactUpdateRequest req)
        {
            if (!ModelState.IsValid)
                return ResponseMessage(
                    ModelStateHelper.BuildValidationErrorResponse(Request, ModelState));

            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var result  = service.UpdateContact(id, req);
                return Ok(result);
            }
        }

        // ── DELETE api/contacts/{id} ──────────────────────────────────────────

        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            using (var db = new PhonebookContext())
            {
                var service = new ContactService(new ContactRepository(db));
                var result  = service.DeleteContact(id);
                return Ok(result);
            }
        }
    }
}
