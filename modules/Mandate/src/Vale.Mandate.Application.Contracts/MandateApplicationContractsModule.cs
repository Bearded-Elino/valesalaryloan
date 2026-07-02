using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Vale.Mandate;

[DependsOn(
    typeof(MandateDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class MandateApplicationContractsModule : AbpModule
{

}
