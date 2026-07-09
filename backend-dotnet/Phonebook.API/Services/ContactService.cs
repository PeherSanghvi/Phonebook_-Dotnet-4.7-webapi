using System;
using System.Collections.Generic;
using System.Linq;
using Phonebook.API.DTOs;
using Phonebook.API.Helpers;
using Phonebook.API.Models;
using Phonebook.API.Repositories;

namespace Phonebook.API.Services
{
    public class ContactService
    {
        private readonly IContactRepository _repo;

        public ContactService(IContactRepository repo)
        {
            _repo = repo;
        }

        // ── Get single ────────────────────────────────────────────────────────

        /// <summary>
        /// Returns the contact or throws InvalidOperationException (prefixed "404:").
        /// </summary>
        public Contact GetContact(int id)
        {
            var contact = _repo.GetById(id);
            if (contact == null)
                throw new InvalidOperationException(
                    $"404: Contact with ID {id} not found.");
            return contact;
        }

        // ── List ──────────────────────────────────────────────────────────────

        public ContactListResponse ListContacts(
            int page, int perPage, string search, string letter)
        {
            int skip = (page - 1) * perPage;
            var (contacts, total) = _repo.GetAll(skip, perPage, search, letter);

            int totalPages = perPage > 0
                ? (int)Math.Ceiling((double)total / perPage)
                : 0;

            return new ContactListResponse
            {
                Success    = true,
                Message    = "Contacts retrieved successfully",
                Data       = contacts.Select(MapToDto).ToList(),
                Total      = total,
                Page       = page,
                PerPage    = perPage,
                TotalPages = totalPages,
            };
        }

        // ── Create ────────────────────────────────────────────────────────────

        public ContactResponse CreateContact(ContactCreateRequest req)
        {
            // Validate phone format
            PhoneValidator.Validate(req.PhoneNumber);

            // Validate email format (optional field)
            if (!string.IsNullOrWhiteSpace(req.Email))
                EmailValidator.Validate(req.Email);

            if (_repo.ExistsByPhone(req.PhoneNumber))
                throw new InvalidOperationException(
                    $"409: A contact with phone number '{req.PhoneNumber}' already exists.");

            if (!string.IsNullOrWhiteSpace(req.Email) && _repo.ExistsByEmail(req.Email))
                throw new InvalidOperationException(
                    $"409: A contact with email '{req.Email}' already exists.");

            var contact = _repo.Create(req);

            return new ContactResponse
            {
                Success = true,
                Message = "Contact created successfully",
                Data    = MapToDto(contact),
            };
        }

        // ── Update ────────────────────────────────────────────────────────────

        public ContactResponse UpdateContact(int id, ContactUpdateRequest req)
        {
            var contact = GetContact(id);

            if (req.PhoneNumber != null)
            {
                PhoneValidator.Validate(req.PhoneNumber);
                if (req.PhoneNumber != contact.PhoneNumber
                    && _repo.ExistsByPhone(req.PhoneNumber, excludeId: id))
                    throw new InvalidOperationException(
                        $"409: A contact with phone number '{req.PhoneNumber}' already exists.");
            }

            if (req.Email != null && !string.IsNullOrWhiteSpace(req.Email))
            {
                EmailValidator.Validate(req.Email);
                if (req.Email != contact.Email
                    && _repo.ExistsByEmail(req.Email, excludeId: id))
                    throw new InvalidOperationException(
                        $"409: A contact with email '{req.Email}' already exists.");
            }

            var updated = _repo.Update(contact, req);

            return new ContactResponse
            {
                Success = true,
                Message = "Contact updated successfully",
                Data    = MapToDto(updated),
            };
        }

        // ── Delete ────────────────────────────────────────────────────────────

        public ContactResponse DeleteContact(int id)
        {
            var contact = GetContact(id);
            _repo.Delete(contact);

            return new ContactResponse
            {
                Success = true,
                Message = "Contact deleted successfully",
                Data    = null,
            };
        }

        // ── Suggestions ───────────────────────────────────────────────────────

        public ContactSuggestionsResponse GetSuggestions(string q)
        {
            var names = string.IsNullOrWhiteSpace(q)
                ? new List<string>()
                : _repo.GetNameSuggestions(q.Trim()).ToList();

            return new ContactSuggestionsResponse
            {
                Success = true,
                Message = "Suggestions retrieved successfully",
                Data    = names,
            };
        }

        // ── Private mapper ────────────────────────────────────────────────────

        public static ContactDto MapToDto(Contact c)
        {
            return new ContactDto
            {
                Id          = c.Id,
                Name        = c.Name,
                PhoneNumber = c.PhoneNumber,
                Email       = c.Email,
                Address     = c.Address,
                CreatedAt   = c.CreatedAt,
            };
        }
    }
}
