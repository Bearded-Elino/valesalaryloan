using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Vale.Integration;

[DependsOn(
    typeof(IntegrationDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class IntegrationApplicationContractsModule : AbpModule
{

}
