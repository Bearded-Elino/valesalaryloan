using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.CreditDecision;

[DependsOn(
    typeof(CreditDecisionApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class CreditDecisionHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(CreditDecisionApplicationContractsModule).Assembly,
            CreditDecisionRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<CreditDecisionHttpApiClientModule>();
        });

    }
}
