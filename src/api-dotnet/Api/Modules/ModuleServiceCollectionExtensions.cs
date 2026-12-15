using Api.Modules.Analytics;
using Api.Modules.Artists;
using Api.Modules.BioPages;
using Api.Modules.Campaigns;
using Api.Modules.DspIntegrations;
using Api.Modules.Identity;
using Api.Modules.Pixels;

namespace Api.Modules;

public static class ModuleServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationModules(this IServiceCollection services)
    {
        IModule[] modules =
        [
            new IdentityModule(),
            new ArtistsModule(),
            new BioPagesModule(),
            new CampaignsModule(),
            new DspIntegrationsModule(),
            new PixelsModule(),
            new AnalyticsModule()
        ];

        foreach (var module in modules)
        {
            module.ConfigureServices(services);
        }

        return services;
    }
}
