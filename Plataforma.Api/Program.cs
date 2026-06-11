
using Microsoft.AspNetCore.Authentication;
using Plataforma.Api.Authentication;
using Plataforma.Api.Installers;


var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
var services = builder.Services;

services.AddServices()
        .AddRepositories(configuration)
        .AddSwagger();

services.AddControllers();
services.AddAuthentication("Basic")
    .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", null);
services.AddEndpointsApiExplorer();

var app = builder.Build();
app.SwaggerConfiguration();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

/*if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}*/



app.MapControllers();
await app.RunAsync();
