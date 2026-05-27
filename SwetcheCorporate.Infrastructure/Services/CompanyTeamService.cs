using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services
{
    public class CompanyTeamService : ICompanyTeamService
    {
        private readonly ISwetchDbContext _context;
        private readonly IEmailService _emailService;
        private readonly ILogger<CompanyTeamService> _logger;

        public CompanyTeamService(
            ISwetchDbContext context, 
            IEmailService emailService, 
            ILogger<CompanyTeamService> logger)
        {
            _context = context;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task<ServiceResponse<Guid>> InviteTeamMemberAsync(Guid businessId, InviteTeamMemberDto dto, CancellationToken ct)
        {
            _logger.LogInformation("Processing team invitation layout matrix operations for target: {Email}", dto.Email);

            // Wrap operations in an explicit database transaction context checkpoint boundary
            using var transaction = await _context.Database.BeginTransactionAsync(ct);

            try
            {
                // A. Validate prerequisites data structures mapping loops
                var business = await _context.Businesses.FindAsync(new object[] { businessId }, ct);
                if (business == null)
                    return new ServiceResponse<Guid> { Code = 404, Message = "Target corporate business workspace context not found." };

                var roleExists = await _context.Roles.AnyAsync(r => r.Id == dto.TargetRoleId, ct);
                if (!roleExists)
                    return new ServiceResponse<Guid> { Code = 404, Message = "The specified privilege dynamic assignment role does not exist." };

                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == dto.Email.ToLower(), ct);
                string assignedSwetcheId;
                string generatedRawPassword = string.Empty;

                if (existingUser == null)
                {
                    // B. Provision a brand new primary User Profile identity tracking row 
                    assignedSwetcheId = "SW-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                    var provisionedUser = new Users
                    {
                        Id = Guid.NewGuid(),
                        SwetcheID = assignedSwetcheId,
                        FirstName = dto.FirstName,
                        LastName = dto.LastName,
                        Othernames = string.Empty,
                        Email = dto.Email,
                        PhoneNumber = string.Empty, Gender = dto.Geneder
                    };
                    _context.Users.Add(provisionedUser);

                    // C. Generate a unique, secure temporary login password passport 
                    generatedRawPassword = GenerateSecureTemporaryPassword();
                    
                    // Securely hash password parameter mapping via BCrypt component
                    string hashedSecretsPassword = BCrypt.Net.BCrypt.EnhancedHashPassword(generatedRawPassword, 11);

                    var authCredential = new UserLogin
                    {
                        Email = dto.Email.ToLower(),
                        PasswordHash = hashedSecretsPassword,
                        MustChangePassword = true, 
                    };
                    _context.UserLogins.Add(authCredential);
                }
                else
                {
                    assignedSwetcheId = existingUser.SwetcheID;

                    // Intercept and trap double mapping allocations configuration checks
                    var isAlreadyMember = await _context.CompanyTeams.AnyAsync(t => t.BusinessId == businessId && t.SwetcheID == assignedSwetcheId, ct);
                    if (isAlreadyMember)
                        return new ServiceResponse<Guid> { Code = 400, Message = "This user identity profile is already a workspace team member." };
                }

                // D. Bind the workspace structural mapping line item
                var teamAssignment = new CompanyTeam
                {
                    Id = Guid.NewGuid(),
                    BusinessId = businessId,
                    SwetcheID = assignedSwetcheId,
                    RoleId = dto.TargetRoleId,
                    InvitationStatus = "PENDING"
                };
                _context.CompanyTeams.Add(teamAssignment);

                // Commit structures tracking inputs pipeline records down into PostgreSQL 
                await _context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                // E. Asynchronously dispatch notification details out-of-band via transaction client engine
                if (!string.IsNullOrEmpty(generatedRawPassword))
                {
                    var fullName = $"{dto.FirstName} {dto.LastName}";
                    // Non-blocking fire-and-forget implementation layer context wrapper choice options
                    _ = Task.Run(() => _emailService.SendTeamInvitationEmailAsync(dto.Email, fullName, business.BusinessName, generatedRawPassword), ct);
                }

                return new ServiceResponse<Guid>
                {
                    Code = 200,
                    Message = "Team member mapped and system credentials notification transmitted cleanly.",
                    Data = teamAssignment.Id
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(ct);
                _logger.LogError(ex, "Transaction aborted. Rollback executed for invitation request profile target: {Email}", dto.Email);
                return new ServiceResponse<Guid> { Code = 500, Message = $"Internal pipeline security execution failure mapping entries: {ex.Message}" };
            }
        }

        private string GenerateSecureTemporaryPassword()
        {
            const string validChars = "ABCDEFGHJKLMNOPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789!@#$%^&*";
            var bytes = new byte[12];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            
            var res = new char[12];
            for (int i = 0; i < 12; i++)
            {
                res[i] = validChars[bytes[i] % validChars.Length];
            }
            return new string(res) + "1@aA"; // Append strict formatting constraints guarantee strings matrix values
        }
    }
}