using Localization.Resources.AbpUi;
using Vale.CreditDecision.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Vale.CreditDecision;

[DependsOn(
    typeof(CreditDecisionApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class CreditDecisionHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(CreditDecisionHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<CreditDecisionResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
