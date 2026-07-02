using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.Mandate;

[DependsOn(
    typeof(MandateApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class MandateHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(MandateApplicationContractsModule).Assembly,
            MandateRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<MandateHttpApiClientModule>();
        });

    }
}
