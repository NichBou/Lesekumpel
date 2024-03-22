using Lesekumpel.Administration;
using Lesekumpel.Game;
using Microsoft.EntityFrameworkCore;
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

namespace Lesekumpel.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class LesekumpelDbContext :
    AbpDbContext<LesekumpelDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */
    public DbSet<Symbol> Symbols { get; set; }
    public DbSet<SymbolGroup> SymbolGroups { get; set; }
    public DbSet<Word> Words { get; set; }
    public DbSet<SelectedWord> SelectedWords { get; set; }
    public DbSet<SymbolResult> SymbolResults { get; set; }

    public DbSet<Teacher> Teachers { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<SchoolClass> SchoolClasses { get; set; }
    public DbSet<SchoolYear> SchoolYears { get; set; }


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

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    #endregion

    public LesekumpelDbContext(DbContextOptions<LesekumpelDbContext> options)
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

        /* Configure your own tables/entities inside here */

        //builder.Entity<YourEntity>(b =>
        //{
        //    b.ToTable(LesekumpelConsts.DbTablePrefix + "YourEntities", LesekumpelConsts.DbSchema);
        //    b.ConfigureByConvention(); //auto configure for the base class props
        //    //...
        //});

        /*
        builder.Entity<Symbol>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "Symbols", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.Characters);

            b.HasOne(x => x.SymbolGroup)
                .WithMany(x => x.Symbols)
                .HasForeignKey(x => x.SymbolGroupId);

            b.HasMany(x => x.Symbols)
                .WithOne(x => x.PreviousSymbol)
                .HasForeignKey(x => x.PreviousSymbolId);
        });

        builder.Entity<SymbolGroup>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "SymbolGroups", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            b.HasMany(x => x.SymbolGroups)
                .WithOne(x => x.PreviousSymbolGroup)
                .HasForeignKey(x => x.PreviousSymbolGroupId);
        });

        builder.Entity<Word>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "Words", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.SyllablesCount);
            //b.Property(x => x.SoundFilename);
            //b.Property(x => x.PictureFilename);
        });

        builder.Entity<SelectedWord>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "SelectedWords", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.PositionCorrect);
            //b.Property(x => x.SyllablesCorrect);

            b.HasOne<SymbolResult>()
                .WithMany()
                .HasForeignKey(x => x.Result);

            b.HasOne<Word>()
                .WithMany()
                .HasForeignKey(x => x.Word);
        });

        builder.Entity<SymbolResult>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "SymbolResults", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.Symbol);
            //b.Property(x => x.DifficultyLevel);

            b.HasOne<Student>()
               .WithMany()
               .HasForeignKey(x => x.Student);
        });

        builder.Entity<Teacher>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "Teachers", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.SchoolClass);

            b.HasOne<IdentityUser>()
               .WithMany()
               .HasForeignKey(x => x.UserId);
        });

        builder.Entity<Student>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "Students", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.QRCodeIdentifier);
            //b.Property(x => x.SchoolClass);

            b.HasOne<IdentityUser>()
               .WithMany()
               .HasForeignKey(x => x.UserId);
        });

        builder.Entity<SchoolClass>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "SchoolClasses", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.Name);

            b.HasOne<SchoolYear>()
                .WithMany()
                .HasForeignKey(x => x.SchoolYear);
        });

        builder.Entity<SchoolYear>(b =>
        {
            b.ToTable(LesekumpelConsts.DbTablePrefix + "SchoolYears", LesekumpelConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props

            //b.Property(x => x.Name);
        });*/
    }
}
