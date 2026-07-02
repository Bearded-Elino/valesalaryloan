using Volo.Abp.Modularity;

namespace Vale.SalaryLoan;

[DependsOn(
    typeof(SalaryLoanApplicationModule),
    typeof(SalaryLoanDomainTestModule)
)]
public class SalaryLoanApplicationTestModule : AbpModule
{

}
