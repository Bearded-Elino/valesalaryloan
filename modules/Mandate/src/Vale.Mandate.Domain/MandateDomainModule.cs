using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.Mandate;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(MandateDomainSharedModule)
)]
public class MandateDomainModule : AbpModule
{

}
