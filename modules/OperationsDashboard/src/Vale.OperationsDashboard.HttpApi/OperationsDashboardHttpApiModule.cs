using Localization.Resources.AbpUi;
using Vale.OperationsDashboard.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Vale.OperationsDashboard;

[DependsOn(
    typeof(OperationsDashboardApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class OperationsDashboardHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(OperationsDashboardHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<OperationsDashboardResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
