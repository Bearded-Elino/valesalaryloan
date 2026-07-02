using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Vale.SalaryLoan.EntityFrameworkCore;

/* This class is needed for EF Core console commands
 * (like Add-Migration and Update-Database commands) */
public class SalaryLoanDbContextFactory : IDesignTimeDbContextFactory<SalaryLoanDbContext>
{
    public SalaryLoanDbContext CreateDbContext(string[] args)
    {
        SalaryLoanEfCoreEntityExtensionMappings.Configure();

        var configuration = BuildConfiguration();

        var builder = new DbContextOptionsBuilder<SalaryLoanDbContext>()
            .UseMySQL(configuration.GetConnectionString("Default"));

        return new SalaryLoanDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Vale.SalaryLoan.DbMigrator/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}
