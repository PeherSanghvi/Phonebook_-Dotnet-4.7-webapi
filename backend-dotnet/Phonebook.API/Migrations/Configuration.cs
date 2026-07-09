using System.Data.Entity.Migrations;
using Phonebook.API.Data;

namespace Phonebook.API.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<PhonebookContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            MigrationsDirectory        = @"Migrations";
        }

        protected override void Seed(PhonebookContext context)
        {
            // Seed data can be added here if needed.
            // Using AddOrUpdate to avoid duplicate inserts on re-runs:
            //   context.Users.AddOrUpdate(u => u.Username, new User { ... });
        }
    }
}
