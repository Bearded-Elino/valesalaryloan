using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.Loan;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(LoanDomainSharedModule)
)]
public class LoanDomainModule : AbpModule
{

}
