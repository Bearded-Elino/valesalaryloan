using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Mandate.EntityFrameworkCore;

[ConnectionStringName(MandateDbProperties.ConnectionStringName)]
public class MandateDbContext : AbpDbContext<MandateDbContext>, IMandateDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public MandateDbContext(DbContextOptions<MandateDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureMandate();
    }
}
