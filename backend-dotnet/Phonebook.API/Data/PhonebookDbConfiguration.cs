using System.Data.Entity;

namespace Phonebook.API.Data
{
    /// <summary>
    /// EF6 DbConfiguration for MySQL.
    /// The actual provider registration (MySqlProviderServices, MySqlClientFactory, connection
    /// factory) is handled declaratively in Web.config via the &lt;entityFramework&gt; and
    /// &lt;system.data&gt; sections, which is the recommended approach for web applications
    /// because it avoids loading MySQL assemblies at type-discovery time.
    ///
    /// This class exists so that the [DbConfigurationType] attribute on PhonebookContext
    /// resolves without error; no code-based registration is needed here.
    /// </summary>
    public class PhonebookDbConfiguration : DbConfiguration
    {
        public PhonebookDbConfiguration()
        {
            // Provider registration is handled by Web.config.
            // Nothing to configure in code.
        }
    }
}
