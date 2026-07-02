using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Vale.OperationsDashboard.EntityFrameworkCore;

[DependsOn(
    typeof(OperationsDashboardDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class OperationsDashboardEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<OperationsDashboardDbContext>(options =>
        {
                /* Add custom repositories here. Example:
                 * options.AddRepository<Question, EfCoreQuestionRepository>();
                 */
        });
    }
}
