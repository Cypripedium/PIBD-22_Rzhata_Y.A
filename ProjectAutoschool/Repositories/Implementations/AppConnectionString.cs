using Microsoft.Extensions.Configuration;

namespace ProjectAutoschool.Repositories.Implementations
{
    internal class AppConnectionString : IConnectionString
    {
        public string ConnectionString { get; }

        public AppConnectionString(IConfiguration configuration)
        {
            ConnectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Failed find string to appsettings.json");
        }
    }
}