using Localization.Resources.AbpUi;
using Vale.Mandate.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Vale.Mandate;

[DependsOn(
    typeof(MandateApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class MandateHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(MandateHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<MandateResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
