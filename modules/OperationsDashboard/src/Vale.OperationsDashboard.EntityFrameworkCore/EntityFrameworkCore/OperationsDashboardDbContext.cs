using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.OperationsDashboard.EntityFrameworkCore;

[ConnectionStringName(OperationsDashboardDbProperties.ConnectionStringName)]
public class OperationsDashboardDbContext : AbpDbContext<OperationsDashboardDbContext>, IOperationsDashboardDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public OperationsDashboardDbContext(DbContextOptions<OperationsDashboardDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureOperationsDashboard();
    }
}
