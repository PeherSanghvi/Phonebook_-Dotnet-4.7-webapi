using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Phonebook.API.DTOs
{
    // ── Create ────────────────────────────────────────────────────────────────

    public class ContactCreateRequest
    {
        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string Name { get; set; }

        [Required]
        [StringLength(20, MinimumLength = 5)]
        public string PhoneNumber { get; set; }

        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(1000)]
        public string Address { get; set; }
    }

    // ── Update (all fields optional) ─────────────────────────────────────────

    public class ContactUpdateRequest
    {
        [StringLength(255, MinimumLength = 1)]
        public string Name { get; set; }

        [StringLength(20, MinimumLength = 5)]
        public string PhoneNumber { get; set; }

        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(1000)]
        public string Address { get; set; }
    }

    // ── Read ──────────────────────────────────────────────────────────────────

    public class ContactDto
    {
        public int      Id          { get; set; }
        public string   Name        { get; set; }
        public string   PhoneNumber { get; set; }
        public string   Email       { get; set; }
        public string   Address     { get; set; }
        public DateTime CreatedAt   { get; set; }
    }

    // ── Single-item envelope ─────────────────────────────────────────────────

    public class ContactResponse
    {
        public bool       Success { get; set; } = true;
        public string     Message { get; set; } = "Operation completed successfully";
        public ContactDto Data    { get; set; }
    }

    // ── List / paginated envelope ─────────────────────────────────────────────

    public class ContactListResponse
    {
        public bool              Success    { get; set; } = true;
        public string            Message    { get; set; } = "Contacts retrieved successfully";
        public List<ContactDto>  Data       { get; set; } = new List<ContactDto>();
        public int               Total      { get; set; }
        public int               Page       { get; set; }
        public int               PerPage    { get; set; }
        public int               TotalPages { get; set; }
    }

    // ── Suggestions envelope ──────────────────────────────────────────────────

    public class ContactSuggestionsResponse
    {
        public bool         Success { get; set; } = true;
        public string       Message { get; set; } = "Suggestions retrieved successfully";
        public List<string> Data    { get; set; } = new List<string>();
    }
}
