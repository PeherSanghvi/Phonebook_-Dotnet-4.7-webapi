using System.Data.Entity;
using Phonebook.API.Models;

namespace Phonebook.API.Data
{
    [DbConfigurationType(typeof(PhonebookDbConfiguration))]
    public class PhonebookContext : DbContext
    {
        public PhonebookContext()
            : base("name=PhonebookContext")
        {
            // Disable EF model creation / migrations on startup —
            // we manage the schema ourselves via Migrations.
            Database.SetInitializer<PhonebookContext>(null);
        }

        public DbSet<User>    Users    { get; set; }
        public DbSet<Contact> Contacts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Users ────────────────────────────────────────────────────────
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique()
                .HasName("ix_users_email");

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique()
                .HasName("ix_users_username");

            // ── Contacts ─────────────────────────────────────────────────────
            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.PhoneNumber)
                .IsUnique()
                .HasName("ix_contacts_phone_number");

            modelBuilder.Entity<Contact>()
                .HasIndex(c => c.CreatedAt)
                .HasName("ix_contacts_created_at_desc");
        }
    }
}
