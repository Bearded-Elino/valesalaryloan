using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.CreditDecision.EntityFrameworkCore;

[ConnectionStringName(CreditDecisionDbProperties.ConnectionStringName)]
public class CreditDecisionDbContext : AbpDbContext<CreditDecisionDbContext>, ICreditDecisionDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public CreditDecisionDbContext(DbContextOptions<CreditDecisionDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureCreditDecision();
    }
}
