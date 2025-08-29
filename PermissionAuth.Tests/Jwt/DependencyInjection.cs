using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using PermissionAuth.DependencyInjection;
using PermissionAuth.Options;

namespace PermissionAuth.Tests.Jwt;

public static class DependencyInjection
{
    public static void AddTestJwt(this IServiceCollection services, IConfiguration configuration)
    {
        var auth0Options = configuration.GetOptions<Auth0Options>(Auth0Options.SectionName);

        services.AddTransient<JwtTokenProvider>();

        services.Configure<JwtBearerOptions>(
            JwtBearerDefaults.AuthenticationScheme,
            options =>
            {
                var config = new OpenIdConnectConfiguration
                {
                    Issuer = auth0Options.Domain
                };

                config.SigningKeys.Add(JwtTokenProvider.SecurityKey);
                options.Configuration = config;
            });
    }
}