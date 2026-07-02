using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Integration.EntityFrameworkCore;

[ConnectionStringName(IntegrationDbProperties.ConnectionStringName)]
public class IntegrationDbContext : AbpDbContext<IntegrationDbContext>, IIntegrationDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public IntegrationDbContext(DbContextOptions<IntegrationDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureIntegration();
    }
}
