using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.Employer;

[DependsOn(
    typeof(EmployerApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class EmployerHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(EmployerApplicationContractsModule).Assembly,
            EmployerRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<EmployerHttpApiClientModule>();
        });

    }
}
