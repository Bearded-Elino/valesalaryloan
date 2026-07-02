using Volo.Abp.Application;
using Volo.Abp.Modularity;
using Volo.Abp.Authorization;

namespace Vale.OperationsDashboard;

[DependsOn(
    typeof(OperationsDashboardDomainSharedModule),
    typeof(AbpDddApplicationContractsModule),
    typeof(AbpAuthorizationModule)
    )]
public class OperationsDashboardApplicationContractsModule : AbpModule
{

}
