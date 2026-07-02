using Localization.Resources.AbpUi;
using Vale.Loan;
using Vale.SalaryLoan.Localization;
using Volo.Abp.Account;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Localization;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement.HttpApi;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using Vale.Loan.EntityFrameworkCore;
using Vale.Mandate;
using Vale.Employer;

namespace Vale.SalaryLoan;

[DependsOn(
    typeof(SalaryLoanApplicationContractsModule),
    typeof(AbpAccountHttpApiModule),
    typeof(AbpIdentityHttpApiModule),
    typeof(AbpPermissionManagementHttpApiModule),
    typeof(AbpTenantManagementHttpApiModule),
    typeof(AbpFeatureManagementHttpApiModule),
    typeof(AbpSettingManagementHttpApiModule),
    typeof(LoanHttpApiModule),
    typeof(LoanApplicationModule),
    typeof(LoanEntityFrameworkCoreModule),
    typeof(MandateHttpApiModule),
    typeof(EmployerHttpApiModule)
    )]
public class SalaryLoanHttpApiModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        ConfigureLocalization();
    }

    private void ConfigureLocalization()
    {
        Configure<AbpLocalizationOptions>(options =>
        {
            options.Resources
                .Get<SalaryLoanResource>()
                .AddBaseTypes(
                    typeof(AbpUiResource)
                );
        });
    }
}
