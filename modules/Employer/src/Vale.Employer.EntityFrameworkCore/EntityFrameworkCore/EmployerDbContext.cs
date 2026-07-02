using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Vale.Employer.EntityFrameworkCore;

[ConnectionStringName(EmployerDbProperties.ConnectionStringName)]
public class EmployerDbContext : AbpDbContext<EmployerDbContext>, IEmployerDbContext
{
    /* Add DbSet for each Aggregate Root here. Example:
     * public DbSet<Question> Questions { get; set; }
     */

    public EmployerDbContext(DbContextOptions<EmployerDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureEmployer();
    }
}
