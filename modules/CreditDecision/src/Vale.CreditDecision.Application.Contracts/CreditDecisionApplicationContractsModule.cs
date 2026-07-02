using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Vale.CreditDecision;

[DependsOn(
    typeof(CreditDecisionDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class CreditDecisionApplicationContractsModule : AbpModule
{

}
