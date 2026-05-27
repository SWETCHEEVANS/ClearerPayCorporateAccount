using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces;

public interface ISwetchDbContext
{
    DbSet<Business> Businesses { get; set; }
    DbSet<WalletAccounts> WalletAccounts { get; set; }
    DbSet<Transaction> Transactions { get; set; }
    DbSet<Users> Users { get; set; }
    DbSet<KybDocument> KybDocument { get; set; }
    DbSet<UserLogin> UserLogins { get; set; }
    DbSet<Beneficiary> Beneficiaries { get; set; }
    DbSet<Client> Clients { get; set; }
    DatabaseFacade Database { get; }
    DbSet<BusinessStakeholders> BusinessDirector { get; set; }
    DbSet<UserSecretMgr> UserSecretMgr { get; set; }
    DbSet<ExchangeRateMarkup> ExchangeRateMarkup { get; set; }
    DbSet<CurrencySwap> CurrencySwaps { get; set; }
    DbSet<InternalPayouts> LocalPayoutMgrs { get; set; }
    DbSet<ExternalPayouts> ExternalPayouts { get; set; }
    DbSet<ExternalReferences> ExternalReferences { get; set; }
    DbSet<PayoutMgr> PayoutMgrs { get; set; }
    DbSet<OtpRecord> OtpRecords { get; set; }
    DbSet<BusinessOpsPartners> BusinessOpsPartners { get; set; }
    DbSet<WalletCreationManager> WalletCreationManager { get; set; }
    DbSet<Role> Roles { get; set; }
    DbSet<Privilege> Privileges { get; set; }
    DbSet<RolePrivilege> RolePrivileges { get; set; }
    DbSet<CompanyTeam> CompanyTeams { get; set; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
