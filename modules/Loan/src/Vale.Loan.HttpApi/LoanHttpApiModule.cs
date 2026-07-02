using Localization.Resources.AbpUi;
using Vale.Loan.Localization;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Microsoft.Extensions.DependencyInjection;

namespace Vale.Loan;

[DependsOn(
    typeof(LoanApplicationContractsModule),
    typeof(AbpAspNetCoreMvcModule))]
public class LoanHttpApiModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        PreConfigure<IMvcBuilder>(mvcBuilder =>
        {
            mvcBuilder.AddApplicationPartIfNotExists(typeof(LoanHttpApiModule).Assembly);
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<LoanResource>()
                .AddBaseTypes(typeof(AbpUiResource));
        });
    }
}
