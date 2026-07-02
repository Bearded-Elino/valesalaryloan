using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.CreditDecision;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(CreditDecisionDomainSharedModule)
)]
public class CreditDecisionDomainModule : AbpModule
{

}
