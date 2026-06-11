using Plataforma.Core.Infra.Data.Base;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Api.Installers
{
    public static class DbConnectionInstaller
    {
        public static IServiceCollection AddConnection<TdbConnection>(this IServiceCollection services, IConfiguration configuration, string connectionStr)
        {
            var connectionString = configuration.GetConnectionString(connectionStr);
            var mySqlConnection = new MySqlDbConnection(connectionString);
            services.AddScoped<IMySqlDbConnection>(provider => mySqlConnection);
            return services;
        }

    }
}
