using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using PermissionAuth.Auth;
using PermissionAuth.Options;

namespace PermissionAuth.Tests.Jwt;

public class JwtTokenProvider
{
    private static readonly JwtSecurityTokenHandler TokenHandler = new();

    private readonly Auth0Options _auth0Options;

    private readonly List<Claim> _claims = [];

    static JwtTokenProvider()
    {
        using var rng = RandomNumberGenerator.Create();
        var secret = new byte[32];
        rng.GetBytes(secret);

        SecurityKey = new SymmetricSecurityKey(secret);
        SigningCredentials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
    }

    public JwtTokenProvider(IOptions<Auth0Options> auth0Options)
    {
        _auth0Options = auth0Options.Value;
    }

    public static SecurityKey SecurityKey { get; }

    private static SigningCredentials SigningCredentials { get; }

    public JwtTokenProvider WithPermission(string permissionName)
    {
        var claim = new Claim(KnownClaims.Permissions, permissionName);
        _claims.Add(claim);

        return this;
    }

    public JwtTokenProvider WithUserId(string userId)
    {
        var claim = new Claim(ClaimTypes.NameIdentifier, userId);
        _claims.Add(claim);

        return this;
    }

    public string Generate()
    {
        var token = new JwtSecurityToken(
            _auth0Options.Domain,
            _auth0Options.Audience,
            _claims,
            expires: DateTime.Now.AddMinutes(10),
            signingCredentials: SigningCredentials);

        return TokenHandler.WriteToken(token);
    }
}