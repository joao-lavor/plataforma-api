using Plataforma.Core.Interfaces.ApiClient;
using Plataforma.Core.Interfaces.Customer;
using Plataforma.Core.Interfaces.ExternalApi;
using Plataforma.Core.Interfaces.Order;
using Plataforma.Core.Interfaces.Product;
using Plataforma.Core.Services.ApiClient;
using Plataforma.Core.Services.Customer;
using Plataforma.Core.Services.ExternalApi;
using Plataforma.Core.Services.Order;
using Plataforma.Core.Services.Product;

namespace Plataforma.Api.Installers
{
    public static class ServicesInstallsers
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IApiClientService, ApiClientService>();

            services.AddScoped<IBrasilApiService, BrasilApiService>();
            services.AddHttpClient("BrasilApi", client =>
            {
                client.BaseAddress = new Uri("https://brasilapi.com.br/");
                client.Timeout = TimeSpan.FromSeconds(10);

            });
            return services;
        }
    }
}
