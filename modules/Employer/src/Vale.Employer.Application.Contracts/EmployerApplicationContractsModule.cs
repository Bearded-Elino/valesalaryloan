using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Vale.Employer;

[DependsOn(
    typeof(EmployerDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class EmployerApplicationContractsModule : AbpModule
{

}
