using Plataforma.Core.Infra.Data.Interfaces.Account;
using Plataforma.Core.Infra.Data.Interfaces.ApiClient;
using Plataforma.Core.Infra.Data.Interfaces.Customer;
using Plataforma.Core.Infra.Data.Interfaces.Order;
using Plataforma.Core.Infra.Data.Interfaces.Product;
using Plataforma.Core.Infra.Data.Repositories.Account;
using Plataforma.Core.Infra.Data.Repositories.ApiClient;
using Plataforma.Core.Infra.Data.Repositories.Customer;
using Plataforma.Core.Infra.Data.Repositories.Order;
using Plataforma.Core.Infra.Data.Repositories.Product;
using Plataforma.Core.Infra.Interfaces;

namespace Plataforma.Api.Installers
{
    public static class RepositoriesInstallers
    {
        public static IServiceCollection AddRepositories(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddConnection<IMySqlDbConnection>(configuration, "minhaConexao");
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrderItemRepository, OrderItemRepository>();
            services.AddScoped<IApiClientRepository, ApiClientRepository>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            return services;
        }
    }
}
