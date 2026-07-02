using Localization.Resources.AbpUi;
using Vale.Integration.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Vale.Integration;

[DependsOn(
    typeof(IntegrationApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class IntegrationHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(IntegrationHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<IntegrationResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
