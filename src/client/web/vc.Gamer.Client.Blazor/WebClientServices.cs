using Microsoft.FluentUI.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace vc.Gamer.Client.Blazor;

public static class WebClientServices
{
    /// <summary>Registers the Fluent UI services and the per-circuit presentation preferences.</summary>
    public static IServiceCollection AddGamerWebClient(this IServiceCollection services)
    {
        services.AddFluentUIComponents();
        services.AddScoped<DeckPreference>();
        services.AddScoped<FirstPlayPreference>();
        return services;
    }
}
