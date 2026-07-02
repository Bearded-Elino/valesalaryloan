using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Collections.Generic;
using System.Text.Json;
using Vale.Employer.Entities;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace Vale.SalaryLoan.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class SalaryLoanDbContext :
    AbpDbContext<SalaryLoanDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }
    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    public DbSet<PartnerCompany> PartnerCompanies { get; set; }


    #endregion

    public SalaryLoanDbContext(DbContextOptions<SalaryLoanDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        //Employer
        //Employer
        builder.Entity<PartnerCompany>(b =>
        {
            b.ToTable("PartnerCompanies");
            b.ConfigureByConvention();

            b.Property(x => x.CompanyCode).IsRequired().HasMaxLength(20);
            b.Property(x => x.CompanyName).IsRequired().HasMaxLength(256);
            b.Property(x => x.ContactEmail).IsRequired().HasMaxLength(256);
            b.Property(x => x.ContactName).IsRequired().HasMaxLength(150);
            b.Property(x => x.ContactNumber).IsRequired().HasMaxLength(20);
            b.Property(x => x.OnboardingStatus).IsRequired();
            b.Property(x => x.ApprovalStatus).IsRequired();
            b.Property(x => x.Industry).IsRequired();
            b.Property(x => x.CompanySize).IsRequired();
            b.Property(x => x.IdentityUserId);
            b.Property(x => x.ReviewedByUserId);

            var jsonListConverter = new ValueConverter<List<string>, string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
                v => JsonSerializer.Deserialize<List<string>>(v, (JsonSerializerOptions?)null) ?? new List<string>());

            b.Property(x => x.CompanyDomains)
                .HasConversion(jsonListConverter)
                .HasColumnType("json");

            b.Property(x => x.Branches)
                .HasConversion(jsonListConverter)
                .HasColumnType("json");

            b.HasIndex(x => x.CompanyCode).IsUnique();
            b.HasIndex(x => x.ContactEmail).IsUnique();
            b.HasIndex(x => x.CompanyName).IsUnique();
            b.HasIndex(x => x.ContactNumber).IsUnique();
        });

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(SalaryLoanConsts.DbTablePrefix + "YourEntities", SalaryLoanConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});
    }
}
