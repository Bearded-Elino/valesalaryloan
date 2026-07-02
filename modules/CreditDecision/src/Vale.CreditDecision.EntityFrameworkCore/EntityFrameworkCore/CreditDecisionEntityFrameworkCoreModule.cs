using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Vale.CreditDecision.EntityFrameworkCore;

[DependsOn(
    typeof(CreditDecisionDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class CreditDecisionEntityFrameworkCoreModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<CreditDecisionDbContext>(options =>
        {
                /* Add custom repositories here. Example:
                 * options.AddRepository<Question, EfCoreQuestionRepository>();
                 */
        });
    }
}
