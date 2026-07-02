using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.Employer;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(EmployerDomainSharedModule)
)]
public class EmployerDomainModule : AbpModule
{

}
