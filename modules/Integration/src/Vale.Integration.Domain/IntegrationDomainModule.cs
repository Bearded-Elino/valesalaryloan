using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.Integration;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(IntegrationDomainSharedModule)
)]
public class IntegrationDomainModule : AbpModule
{

}
