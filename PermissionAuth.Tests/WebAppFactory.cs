using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;
using PermissionAuth.DependencyInjection;
using PermissionAuth.Options;
using PermissionAuth.Tests.Jwt;

namespace PermissionAuth.Tests;

public sealed class WebAppFactory : WebApplicationFactory<Program>
{
    private static readonly Dictionary<string, string?> Configuration = new()
    {
        { "Logging:LogLevel:Default", "Information" }
    };
    
    private IConfiguration _configuration = null!;
    
    public JwtTokenProvider JwtTokenProvider => GetService<JwtTokenProvider>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var configuration = new ConfigurationManager();
        configuration.AddInMemoryCollection(Configuration);

        builder.UseConfiguration(configuration);

        builder.ConfigureAppConfiguration(x =>
        {
            _configuration = x.Build();
        });
        
        builder.ConfigureLogging(x =>
        {
            x.ClearProviders();

            x.AddSimpleConsole(sc =>
            {
                sc.IncludeScopes = true;
                sc.TimestampFormat = "[yyyy-MM-dd HH:mm:ss.fff] ";
                sc.ColorBehavior = LoggerColorBehavior.Enabled;
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.AddAndValidateOptions<Auth0Options>(Auth0Options.SectionName);
            services.AddTestJwt(_configuration);
        });

        base.ConfigureWebHost(builder);
    }

    public TService GetService<TService>()
        where TService : class
    {
        return Services.GetRequiredService<TService>();
    }

    public TService GetScopedService<TService>()
        where TService : class
    {
        var scope = Services
            .GetRequiredService<IServiceScopeFactory>()
            .CreateScope();

        var service = scope.ServiceProvider.GetRequiredService<TService>();

        return service;
    }

    public HttpClient CreateAuthorizedClient()
    {
        var jwtTokenProvider = JwtTokenProvider;
        return CreateAuthorizedClient(jwtTokenProvider);
    }

    public HttpClient CreateAuthorizedClient(string permission)
    {
        var userId = Guid.CreateVersion7();

        return CreateAuthorizedClient(userId, permission);
    }

    public HttpClient CreateAuthorizedClient(Guid userId)
    {
        var jwtTokenProvider = JwtTokenProvider.WithUserId(userId.ToString());

        return CreateAuthorizedClient(jwtTokenProvider);
    }

    public HttpClient CreateAuthorizedClient(Guid userId, string permission)
    {
        var jwtTokenProvider = JwtTokenProvider
            .WithUserId(userId.ToString())
            .WithPermission(permission);

        return CreateAuthorizedClient(jwtTokenProvider);
    }

    public HttpClient CreateAuthorizedClient(JwtTokenProvider jwtTokenProvider)
    {
        var token = jwtTokenProvider.Generate();
        var client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(JwtBearerDefaults.AuthenticationScheme, token);
        return client;
    }
}