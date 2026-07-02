using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.Integration;

[DependsOn(
    typeof(IntegrationApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class IntegrationHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(IntegrationApplicationContractsModule).Assembly,
            IntegrationRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<IntegrationHttpApiClientModule>();
        });

    }
}
