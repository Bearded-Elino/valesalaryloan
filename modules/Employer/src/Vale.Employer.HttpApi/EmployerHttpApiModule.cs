using Localization.Resources.AbpUi;
using Microsoft.Extensions.DependencyInjection;
using System;
using Vale.Employer.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;

namespace Vale.Employer;

[DependsOn(
    typeof(EmployerApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class EmployerHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(EmployerHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Console.WriteLine("=== EmployerHttpApiModule loaded ===");

        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<EmployerResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
