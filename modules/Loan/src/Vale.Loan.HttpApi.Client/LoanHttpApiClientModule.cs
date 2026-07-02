using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.Http.Client;
using Volo.Abp.Modularity;
using Volo.Abp.VirtualFileSystem;

namespace Vale.Loan;

[DependsOn(
    typeof(LoanApplicationContractsModule),
    typeof(AbpHttpClientModule))]
public class LoanHttpApiClientModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddHttpClientProxies(
            typeof(LoanApplicationContractsModule).Assembly,
            LoanRemoteServiceConsts.RemoteServiceName
        );

        Configure<AbpVirtualFileSystemOptions>(options =>
        {
            options.FileSets.AddEmbedded<LoanHttpApiClientModule>();
        });

    }
}
