using System.ComponentModel.DataAnnotations;

namespace PermissionAuth.Options;

/// <summary>
///     Auth0 options.
/// </summary>
public sealed class Auth0Options
{
    public const string SectionName = "Auth0";

    [Required]
    public string Domain { get; set; } = string.Empty;

    [Required]
    public string ClientId { get; set; } = string.Empty;

    [Required]
    public string ClientSecret { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;
}