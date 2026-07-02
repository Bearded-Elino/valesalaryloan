using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.SettingManagement;
using Volo.Abp.TenantManagement;
using Vale.Loan;
using Vale.Mandate;
using Vale.Employer;

namespace Vale.SalaryLoan;

[DependsOn(
    typeof(SalaryLoanDomainModule),
    typeof(AbpAccountApplicationModule),
    typeof(SalaryLoanApplicationContractsModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(LoanApplicationModule),
    typeof(MandateApplicationModule),
    typeof(EmployerApplicationModule)
    )]
public class SalaryLoanApplicationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<SalaryLoanApplicationModule>();
        });
    }
}
