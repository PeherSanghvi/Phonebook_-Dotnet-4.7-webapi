using System.Data.Entity.Migrations;

namespace Phonebook.API.Migrations
{
    /// <summary>
    /// Initial migration — creates the `users` and `contacts` tables
    /// to match the schema already created by the Python/Alembic backend.
    /// Running this migration is only needed if you start from an empty MySQL DB.
    /// </summary>
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            // ── users ─────────────────────────────────────────────────────────
            CreateTable(
                "users",
                c => new
                {
                    id              = c.Int(nullable: false, identity: true),
                    full_name       = c.String(nullable: false, maxLength: 255),
                    email           = c.String(nullable: false, maxLength: 255),
                    username        = c.String(nullable: false, maxLength: 100),
                    hashed_password = c.String(nullable: false, maxLength: 255),
                    created_at      = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.id)
                .Index(t => t.email,    unique: true, name: "ix_users_email")
                .Index(t => t.username, unique: true, name: "ix_users_username");

            // ── contacts ──────────────────────────────────────────────────────
            CreateTable(
                "contacts",
                c => new
                {
                    id           = c.Int(nullable: false, identity: true),
                    name         = c.String(nullable: false, maxLength: 255),
                    phone_number = c.String(nullable: false, maxLength: 20),
                    email        = c.String(maxLength: 255),
                    address      = c.String(),
                    created_at   = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.id)
                .Index(t => t.phone_number, unique: true, name: "ix_contacts_phone_number")
                .Index(t => t.created_at,               name: "ix_contacts_created_at_desc");
        }

        public override void Down()
        {
            DropTable("contacts");
            DropTable("users");
        }
    }
}
