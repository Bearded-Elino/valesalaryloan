using Volo.Abp.Domain;
using Volo.Abp.Modularity;

namespace Vale.OperationsDashboard;

[DependsOn(
    typeof(AbpDddDomainModule),
    typeof(OperationsDashboardDomainSharedModule)
)]
public class OperationsDashboardDomainModule : AbpModule
{

}
