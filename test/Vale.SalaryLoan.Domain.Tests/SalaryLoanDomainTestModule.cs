using Volo.Abp.Modularity;

namespace Vale.SalaryLoan;

[DependsOn(
    typeof(SalaryLoanDomainModule),
    typeof(SalaryLoanTestBaseModule)
)]
public class SalaryLoanDomainTestModule : AbpModule
{

}
