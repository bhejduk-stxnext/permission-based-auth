namespace PermissionAuth.DependencyInjection;

public static class OptionsExtensions
{
    /// <summary>
    ///     Gets options from <paramref name="configuration" /> and maps them into <typeparamref name="TOptions" />.
    /// </summary>
    public static TOptions GetOptions<TOptions>(this IConfiguration configuration, string? sectionName = null)
    {
        sectionName ??= typeof(TOptions).Name;

        var configurationSettingsSection = configuration.GetSection(sectionName);

        var settings = configurationSettingsSection.Get<TOptions>();

        ArgumentNullException.ThrowIfNull(settings);

        return settings;
    }

    public static IServiceCollection AddAndValidateOptions<T>(this IServiceCollection services, string? sectionName = null)
        where T : class
    {
        sectionName ??= typeof(T).Name;

        services
            .AddOptions<T>()
            .Configure<IConfiguration>((settings, configuration) =>
            {
                configuration
                    .GetSection(sectionName)
                    .Bind(settings);
            })
            .ValidateOnStart();

        return services;
    }
}