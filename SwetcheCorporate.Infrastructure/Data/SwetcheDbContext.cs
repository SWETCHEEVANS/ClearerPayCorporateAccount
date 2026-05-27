using Microsoft.EntityFrameworkCore;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Data;

public class SwetchDbContext : DbContext, ISwetchDbContext
{
    public SwetchDbContext(DbContextOptions<SwetchDbContext> options)
        : base(options) { }

    public DbSet<Business> Businesses { get; set; }
    public DbSet<WalletAccounts> WalletAccounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Users> Users { get; set; }
    public DbSet<UserLogin> UserLogins { get; set; }
    public DbSet<KybDocument> KybDocument { get; set; }
    public DbSet<BusinessStakeholders> BusinessDirector { get; set; }
    public DbSet<Beneficiary> Beneficiaries { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<UserSecretMgr> UserSecretMgr { get; set; }
    public DbSet<ExchangeRateMarkup> ExchangeRateMarkup { get; set; }
    public DbSet<CurrencySwap> CurrencySwaps { get; set; }
    public DbSet<InternalPayouts> LocalPayoutMgrs { get; set; }
    public DbSet<PayoutMgr> PayoutMgrs { get; set; }
    public DbSet<ExternalPayouts> ExternalPayouts { get; set; }
    public DbSet<ExternalReferences> ExternalReferences { get; set; }
    public DbSet<OtpRecord> OtpRecords { get; set; }
    public DbSet<BusinessOpsPartners> BusinessOpsPartners { get; set; }
    public DbSet<WalletCreationManager> WalletCreationManager { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Privilege> Privileges { get; set; }
    public DbSet<RolePrivilege> RolePrivileges { get; set; }
    public DbSet<CompanyTeam> CompanyTeams { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        DbSeeder.SeedClient(modelBuilder);
        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);

        // Ensure SwetcheID is unique and indexed for fast lookups
        modelBuilder.Entity<Business>().HasIndex(b => b.SwetcheID).IsUnique();

        modelBuilder.Entity<Users>().HasIndex(u => u.SwetcheID).IsUnique();

        // Enforce the Uppercase Alphanumeric constraint we discussed
        modelBuilder
            .Entity<Business>()
            .Property(b => b.SwetcheID)
            .HasMaxLength(10)
            .IsFixedLength();

        modelBuilder
            .Entity<Business>()
            .HasOne(b => b.User) // A Business has one User (Owner/Creator)
            .WithMany() // A User can create/own multiple businesses
            .HasForeignKey(b => b.SwetcheID) // 🔥 Map it to your new explicit FK column
            .HasPrincipalKey(u => u.SwetcheID);

        modelBuilder.Entity<Transaction>().HasIndex(t => t.TransactionReference).IsUnique();

        // 2. Account Lookup Index
        // Essential for pulling transaction history for a specific wallet.
        modelBuilder.Entity<Transaction>().HasIndex(t => t.SourceAccountNumber);
        modelBuilder.Entity<Transaction>().HasIndex(t => t.ExternalSyncStatus);
        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.Amount).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.Fee).HasPrecision(18, 2);
        modelBuilder.Entity<Transaction>().Property(t => t.TotalAmount).HasPrecision(18, 2);
        modelBuilder.Entity<UserSecretMgr>().HasIndex(u => u.SwetcheID).IsUnique();

        modelBuilder.Entity<RolePrivilege>().HasKey(rp => new { rp.RoleId, rp.PrivilegeId });

        // Set up Foreign Key relationships
        modelBuilder
            .Entity<RolePrivilege>()
            .HasOne(rp => rp.Role)
            .WithMany(r => r.RolePrivileges)
            .HasForeignKey(rp => rp.RoleId);

        modelBuilder
            .Entity<RolePrivilege>()
            .HasOne(rp => rp.Privilege)
            .WithMany(p => p.RolePrivileges)
            .HasForeignKey(rp => rp.PrivilegeId);
    }
}
