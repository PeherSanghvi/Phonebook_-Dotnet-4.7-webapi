using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;

namespace Phonebook.API.DTOs
{
    // ── Create ────────────────────────────────────────────────────────────────
    // [JsonProperty] names match the snake_case keys the Vue frontend sends.
    // The CamelCasePropertyNamesContractResolver only affects *serialization*
    // (output); for *deserialization* (input) the explicit [JsonProperty] name
    // takes precedence, so "phone_number" in the request body maps correctly.

    public class ContactCreateRequest
    {
        [JsonProperty("name")]
        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string Name { get; set; }

        [JsonProperty("phone_number")]
        [Required]
        [StringLength(20, MinimumLength = 5)]
        public string PhoneNumber { get; set; }

        [JsonProperty("email")]
        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        [JsonProperty("address")]
        [StringLength(1000)]
        public string Address { get; set; }
    }

    // ── Update (all fields optional) ─────────────────────────────────────────

    public class ContactUpdateRequest
    {
        [JsonProperty("name")]
        [StringLength(255, MinimumLength = 1)]
        public string Name { get; set; }

        [JsonProperty("phone_number")]
        [Required(AllowEmptyStrings = false)]
        [StringLength(20, MinimumLength = 5)]
        public string PhoneNumber { get; set; }

        [JsonProperty("email")]
        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        [JsonProperty("address")]
        [StringLength(1000)]
        public string Address { get; set; }
    }

    // ── Read ──────────────────────────────────────────────────────────────────
    // Response DTOs use snake_case [JsonProperty] so the Vue frontend receives
    // the same property names it already references (contact.phone_number,
    // contact.created_at, etc.).  The CamelCaseContractResolver is overridden
    // at the property level by explicit [JsonProperty] names.

    public class ContactDto
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("phone_number")]
        public string PhoneNumber { get; set; }

        [JsonProperty("email")]
        public string Email { get; set; }

        [JsonProperty("address")]
        public string Address { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    // ── Single-item envelope ─────────────────────────────────────────────────

    public class ContactResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; } = true;

        [JsonProperty("message")]
        public string Message { get; set; } = "Operation completed successfully";

        [JsonProperty("data")]
        public ContactDto Data { get; set; }
    }

    // ── List / paginated envelope ─────────────────────────────────────────────

    public class ContactListResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; } = true;

        [JsonProperty("message")]
        public string Message { get; set; } = "Contacts retrieved successfully";

        [JsonProperty("data")]
        public List<ContactDto> Data { get; set; } = new List<ContactDto>();

        [JsonProperty("total")]
        public int Total { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }

        [JsonProperty("per_page")]
        public int PerPage { get; set; }

        [JsonProperty("total_pages")]
        public int TotalPages { get; set; }
    }

    // ── Suggestions envelope ──────────────────────────────────────────────────

    public class ContactSuggestionsResponse
    {
        [JsonProperty("success")]
        public bool Success { get; set; } = true;

        [JsonProperty("message")]
        public string Message { get; set; } = "Suggestions retrieved successfully";

        [JsonProperty("data")]
        public List<string> Data { get; set; } = new List<string>();
    }
}
