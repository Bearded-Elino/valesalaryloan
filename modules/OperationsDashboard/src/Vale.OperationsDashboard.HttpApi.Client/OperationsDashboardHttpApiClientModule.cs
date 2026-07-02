using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.OperationsDashboard;

[DependsOn(
    typeof(OperationsDashboardApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class OperationsDashboardHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(OperationsDashboardApplicationContractsModule).Assembly,
            OperationsDashboardRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<OperationsDashboardHttpApiClientModule>();
        });

    }
}
