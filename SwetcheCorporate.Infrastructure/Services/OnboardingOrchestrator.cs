using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SwetcheCorporate.Application.Common;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.DTOs.External;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Infrastructure.Services;

public class OnboardingOrchestrator
{
    private readonly ISwetchDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ICorporateAccountService _acctService;
    private readonly ILogger<OnboardingOrchestrator> _logger;

    public OnboardingOrchestrator(
        ISwetchDbContext context,
        ILogger<OnboardingOrchestrator> logger,
        IEmailService emailService,
        ICorporateAccountService acctService
    )
    {
        _context = context;
        _emailService = emailService;
        _logger = logger;
        _acctService = acctService;
    }

    public async Task<ServiceResponse<RegistrationResponseDto>> RegisterNewUserAndBusinessAsync(
        RegistrationRequestDto request
    )
    {
        var dbContext = _context as DbContext;
        if (dbContext == null)
            throw new Exception("Database context error");

        if (await _context.Users.AnyAsync(u => u.Email == request.BusinessOwnerInfo.Email))
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 400,
                Message = "Email is already in use.",
            };

        if (await _context.Users.AnyAsync(u => u.BVN == request.BusinessOwnerInfo.BVN))
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 400,
                Message = "This BVN is already registered.",
            };

        if (
            await _context.Businesses.AnyAsync(b =>
                b.RegistrationNumber == request.businessInfo.RegistrationNumber
            )
        )
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 400,
                Message = "Business RC Number is already registered.",
            };

        string newSwetcheId = SwetcheIdGenerator.Generate();
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.BusinessOwnerInfo.Password);

        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            _context.UserLogins.Add(
                new UserLogin
                {
                    Email = request.BusinessOwnerInfo.Email,
                    PasswordHash = passwordHash,
                    // LastLogin = DateTime.UtcNow,
                }
            );

            _context.Users.Add(
                new Users
                {
                    Id = Guid.NewGuid(),
                    SwetcheID = newSwetcheId,
                    FirstName = request.BusinessOwnerInfo.Firstname,
                    LastName = request.BusinessOwnerInfo.Lastname,
                    Othernames = request.BusinessOwnerInfo.Othernames,
                    Email = request.BusinessOwnerInfo.Email,
                    PhoneNumber = request.BusinessOwnerInfo.PhoneNumber,
                    Gender = request.BusinessOwnerInfo.Gender,
                    BVN = request.BusinessOwnerInfo.BVN,
                    NIN = request.BusinessOwnerInfo.NIN,
                    Role = request.BusinessOwnerInfo.Role,
                    CreatedAt = DateTime.UtcNow,
                }
            );

            _context.Businesses.Add(
                new Business
                {
                    SwetcheID = newSwetcheId,
                    BusinessName = request.businessInfo.BusinessName,
                    RegistrationNumber = request.businessInfo.RegistrationNumber,
                    EntityType = request.businessInfo.EntityType,
                    Activity = request.businessInfo.Activity,
                    Address = request.businessInfo.Address,
                    State = request.businessInfo.State,
                    City = request.businessInfo.City,
                    Lga = request.businessInfo.Lga,
                    PostalCode = request.businessInfo.PostalCode,
                    IncorporationDate = request.businessInfo.DateOfIncorporation,
                    LegalBusinessName = request.LegalIdentity.BusinessName,
                    LegalAddress = request.LegalIdentity.Address,
                    LegalCity = request.LegalIdentity.City,
                    LegalState = request.LegalIdentity.State,
                    LegalCountry = request.LegalIdentity.Country,
                    KYBStage = request.businessInfo.KybStage,
                    KYBStatus = OnboardingStatuses.PendingKYB,
                    Status = "Pending Approval",
                    CreatedAt = DateTime.UtcNow,
                }
            );
            _context.WalletCreationManager.Add(
                new WalletCreationManager
                {
                    SwetcheID = newSwetcheId,
                    CurrencyCode = "NGN",
                    RegNumber = request.businessInfo.RegistrationNumber,
                    Status = "Pending Approval",
                    WalletType = "External",
                    CreatedAt = DateTime.UtcNow,
                }
            );

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Registration successful for SwetcheID: {Id}", newSwetcheId);

            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 200,
                Message = "Successful",
                Data = new RegistrationResponseDto
                {
                    SwetcheID = newSwetcheId,
                    ResponseCode = "00",
                },
            };
        }
        catch (DbUpdateException ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Database constraint violation during registration");
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 409,
                Message = "User or Business details already exist.",
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Unexpected error during registration");
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 500,
                Message = "Registration failed due to a system error.",
            };
        }
    }

    public async Task<OpenAccountResponse> ApproveOnboarding(ApproveOnboardingDTO dto)
    {
        try
        {
            _logger.LogInformation(
                "Initiating Corporate Account Opening for: {BusinessName}",
                dto.SwetcheID
            );
            // var uniqueSwetcheId = StringGenerator.GenerateSwetcheID();
            var bizdetails = await GetBusinessByRegistrationNumberAsync(dto.RegNumber);
            if (bizdetails == null)
            {
                return new OpenAccountResponse
                {
                    status = 404,
                    message = "Swetche ID does not exist!",
                    data = null,
                };
            }
            var userdetails = await _context
                .Users.Where(x => x.SwetcheID == dto.SwetcheID)
                .FirstOrDefaultAsync();

            var krereq = new KrediCustomerAccountOpen
            {
                first_name = userdetails.FirstName,
                last_name = userdetails.LastName,
                middle_name = userdetails.Othernames,
                address = userdetails.Address,
                bvn = userdetails.BVN,
                phone = userdetails.PhoneNumber,
                email = userdetails.Email,
                country = "NGA",
                gender = null,
            };
            var openaccountresponse = await _acctService.OpenCorporateAccountAsync(
                new OpenAccountRequestDTO
                {
                    SwetcheID = dto.SwetcheID,
                    details = krereq,
                    RegNumber = dto.RegNumber,
                    ApprovedBy = null,
                }
            );
            if (openaccountresponse.status == 200)
            {
                var walletReg = await _context
                    .WalletCreationManager.Where(x =>
                        x.SwetcheID == dto.SwetcheID && x.RegNumber == dto.RegNumber
                    )
                    .OrderBy(x => x.CreatedAt) // Sorts oldest to newest (ascending)
                    .FirstOrDefaultAsync();

                walletReg.Status = "Completed";
                walletReg.Remark = "Wallet Created";

                _context.WalletCreationManager.Update(walletReg);
                await _context.SaveChangesAsync();

                return new OpenAccountResponse
                {
                    status = 200,
                    message = "Corporate account opened and registered successfully.",
                    data = new VirtualAccountDetails()
                    {
                        AccountName = openaccountresponse.data.AccountName,
                        AccountNumber = openaccountresponse.data.AccountNumber.ToString(),
                        AccountReference = openaccountresponse.data.AccountReference,
                        BankName = "KREDI",
                        Status = "ACTIVE",
                    },
                };
            }

            return new OpenAccountResponse
            {
                status = openaccountresponse.status,
                message = openaccountresponse.message,
                data = null,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to open corporate account for {Business}", dto.RegNumber);
            return new OpenAccountResponse
            {
                status = 500,
                message = $"Account Opening Failed: {ex.Message}",
            };
        }
    }

    public async Task<ServiceResponse<bool>> AddBusinessOperationalPartnersAsync(
        BusinessOpsDto request
    )
    {
        var dbContext = _context as DbContext; // Ensure transaction support

        // 1. Better Validation (No throwing exceptions)
        var userExists = await _context.Users.AnyAsync(u => u.SwetcheID == request.SwetcheID);
        if (!userExists)
            return new ServiceResponse<bool> { Code = 404, Message = "Invalid SwetcheID." };

        // var business = await _context
        //     .Businesses.Where(b => b.RegistrationNumber == request.BusinessId)
        //     .FirstOrDefault();

        var business = await _context
            .Businesses.Where(b => b.RegistrationNumber == request.BusinessId)
            .FirstOrDefaultAsync();

        if (business == null)
            return new ServiceResponse<bool>
            {
                Code = 404,
                Message = "Business Registration Number does not exist.",
            };

        // 2. Prepare Data in Memory
        var opsList = request
            .OpsCountry.Select(country => new BusinessOpsPartners
            {
                SwetcheID = request.SwetcheID,
                BusinessId = request.BusinessId,
                SourceOfFunds = request.SourceOfFunds,
                RequireRegulatoryApproval = request.RequireRegulatoryApproval,
                LicenseName = request.LicenseName,
                LicenseDocument = request.LicenseDocument,
                CountryOfOperation = country.CountryName,
                Type = country.OpsType,
                OpsPartners = country.Partners,
                FundingMethodology = request.FundingMethodology,
                PurposeOfAccount = request.PurposeOfAccount,
                Clients = request.Clients,
                CreatedAt = DateTime.UtcNow,
            })
            .ToList();

        business.KYBStage = request.KYBStage;
        // 3. Single Transactional Save
        await using var transaction = await dbContext.Database.BeginTransactionAsync();
        try
        {
            _context.BusinessOpsPartners.AddRange(opsList);
            _context.Businesses.Update(business);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Data = true,
                Message = "Business Operation Partners added successfully.",
            };
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Failed to add Business Ops for {BusinessId}", request.BusinessId);
            return new ServiceResponse<bool> { Code = 500, Message = "A system error occurred." };
        }
    }

    // --- GET PARTNERS ---
    public async Task<ServiceResponse<List<BusinessOpsPartners>>> GetBusinessOpsPartnersAsync(
        string businessId,
        CancellationToken cancellationToken
    ) // 🔥 FIX: Accept the token from the Controller layer
    {
        _logger.LogInformation(
            "Retrieving operational partners for Business ID: {BusinessId}",
            businessId
        );

        try
        {
            var opsdetails = await _context
                .BusinessOpsPartners.AsNoTracking()
                .Where(b => b.BusinessId == businessId)
                .ToListAsync(cancellationToken); // 🔥 FIX: Pass the valid scoped token down to Npgsql

            return new ServiceResponse<List<BusinessOpsPartners>>
            {
                Code = 200, // Always 200 OK because the database query completed cleanly
                Data = opsdetails,
                Message = opsdetails.Any()
                    ? "Operational partners retrieved successfully."
                    : "No operational partners found for this business structure.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to load operational partner matrix for Business ID: {BusinessId}",
                businessId
            );
            return new ServiceResponse<List<BusinessOpsPartners>>
            {
                Code = 500,
                Message =
                    "Internal database connection failure while reading operational partner data streaming lanes.",
            };
        }
    }

    // --- UPDATE PARTNER LIST ---
    public async Task<ServiceResponse<bool>> UpdateBusinessOpsPartnerAsync(UpdateBusinessOpsDto req)
    {
        try
        {
            var record = await _context
                .BusinessOpsPartners.Where(x => x.BusinessId == req.BusinessId)
                .FirstOrDefaultAsync();

            if (record == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "Partner record not found.",
                };
            record.CountryOfOperation = req.CountryOfOperation;
            record.FundingMethodology = req.FundingMethodology;
            record.LicenseDocument = req.LicenseDocument;
            record.LicenseName = req.LicenseName;
            record.PurposeOfAccount = req.PurposeOfAccount;
            record.RequireRegulatoryApproval = req.RequireRegulatoryApproval;
            record.SourceOfFunds = req.SourceOfFunds;
            record.OpsPartners = req.OpsPartners;
            record.Clients = req.Clients;
            record.Type = req.Type; // Update the partner string/list

            _context.BusinessOpsPartners.Update(record);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Data = true,
                Message = "Partner list updated.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating partner {Id}", req.BusinessId);
            return new ServiceResponse<bool> { Code = 500, Message = "Internal error." };
        }
    }

    // --- REMOVE PARTNER RECORD ---
    public async Task<ServiceResponse<bool>> RemoveBusinessOpsPartnerAsync(Guid partnerRecordId)
    {
        try
        {
            var record = await _context.BusinessOpsPartners.FindAsync(partnerRecordId);
            if (record == null)
                return new ServiceResponse<bool>
                {
                    Code = 404,
                    Message = "Partner record not found.",
                };

            _context.BusinessOpsPartners.Remove(record);
            await _context.SaveChangesAsync();

            return new ServiceResponse<bool>
            {
                Code = 200,
                Data = true,
                Message = "Partner record removed successfully.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing partner {Id}", partnerRecordId);
            return new ServiceResponse<bool> { Code = 500, Message = "Internal error." };
        }
    }

    public async Task<ServiceResponse<bool>> UpdateBusinessDetailsAsync(
        UpdateBusinessRequestDto request
    )
    {
        try
        {
            // 1. Fetch the existing business
            var business = await _context.Businesses.FirstOrDefaultAsync(b =>
                b.RegistrationNumber == request.BusinessId
            );

            if (business == null)
            {
                return new ServiceResponse<bool> { Code = 404, Message = "Business not found." };
            }

            // 2. Security/Business Rule: Prevent updates if already approved (Optional)
            if (business.KYBStatus == OnboardingStatuses.Approved)
            {
                return new ServiceResponse<bool>
                {
                    Code = 400,
                    Message =
                        "Cannot update details of an already approved business. Please contact support.",
                };
            }

            // 3. Validation: If the RC Number is changing, ensure it's not taken
            if (
                !string.IsNullOrEmpty(request.RegistrationNumber)
                && request.RegistrationNumber != business.RegistrationNumber
            )
            {
                var exists = await _context.Businesses.AnyAsync(b =>
                    b.RegistrationNumber == request.RegistrationNumber
                    && b.RegistrationNumber != request.BusinessId
                );

                if (exists)
                {
                    return new ServiceResponse<bool>
                    {
                        Code = 400,
                        Message = "The new Registration Number is already in use.",
                    };
                }
                business.RegistrationNumber = request.RegistrationNumber;
            }

            // 4. Update fields (Null-coalescing to allow partial updates)
            business.BusinessName = request.BusinessName ?? business.BusinessName;
            business.EntityType = request.EntityType ?? business.EntityType;
            business.Activity = request.Activity ?? business.Activity;
            business.Address = request.Address ?? business.Address;
            business.State = request.State ?? business.State;
            business.City = request.City ?? business.City;
            business.Lga = request.Lga ?? business.Lga;
            business.LegalBusinessName = request.LegalIdentity.BusinessName;
            business.LegalAddress = request.LegalIdentity.Address;
            business.LegalCity = request.LegalIdentity.City;
            business.LegalState = request.LegalIdentity.State;
            business.LegalCountry = request.LegalIdentity.Country;
            business.KYBStatus = request.KYBStatus;
            business.KYBStage = request.KYBStage;
            if (request.DateOfIncorporation.HasValue)
            {
                business.IncorporationDate = request.DateOfIncorporation.ToString();
            }

            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Business {Id} details updated successfully.", business.Id);

            return new ServiceResponse<bool>
            {
                Code = 200,
                Data = true,
                Message = "Business details updated successfully.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error updating business details for ID: {Id}",
                request.BusinessId
            );
            return new ServiceResponse<bool>
            {
                Code = 500,
                Message = "Internal server error during update.",
            };
        }
    }

    public async Task<ServiceResponse<RegistrationResponseDto>> AddBusinessDirectorAsync(
        DirectorUploadRequest request
    )
    {
        try
        {
            var business = await _context
                .Businesses.Where(b => b.RegistrationNumber == request.RegistrationNumber)
                .FirstOrDefaultAsync();

            if (business == null)
            {
                return new ServiceResponse<RegistrationResponseDto>
                {
                    Code = 404,
                    Message =
                        "Business Registratoin Number not found. Please register the first before adding a stakeholder",
                };
            }
            var director = new BusinessStakeholders
            {
                Id = Guid.NewGuid(),
                SwetcheID = request.SwetcheID,
                BusinessID = request.RegistrationNumber,
                FullName = request.FullName,
                BVN = request.BVN,
                NIN = request.NIN,
                DateOfBirth = request.DateOfBirth,
                IDType = request.IDType,
                IDFilePath = request.IDFilePath,
                Designation = request.Designation,
                SharePercentage = request.SharePercentage,
                IsSignatory = request.IsSignatory,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.ResidentialAddress,
                ShareholderType = request.ShareholderType,
                Nationality = request.Nationality,
                City = request.City,
                CountryOfResidence = request.CountryOfResidence,
                IncoprationDate = request.IncoprationDate,
                IncoprationDocs = request.IncoprationDocs,
                IncorporationOfCountry = request.IncorporationOfCountry,
                ProofofAddress = request.ProofofAddress,
                RegNumber = request.RegNumber,
                State = request.State,
                ZipCode = request.ZipCode,
            };

            _context.BusinessDirector.Add(director);
            business.KYBStage = request.KYBStage;

            _context.Businesses.Update(business);
            await _context.SaveChangesAsync();

            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 200,
                Message = "Successful",
                Data = new RegistrationResponseDto
                {
                    SwetcheID = request.SwetcheID,
                    ResponseCode = "00",
                },
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to add director for Business {Id}",
                request.RegistrationNumber
            );
            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 500,
                Message = "Failed to save director details.",
            };
        }
    }

    // --- READ (BY ID) ---
    public async Task<ServiceResponse<BusinessStakeholders>> GetByIdAsync(Guid id)
    {
        _logger.LogInformation("Fetching business stakeholder details for ID: {StakeholderId}", id);

        var stakeholder = await _context.BusinessDirector.FindAsync(id); // Using the table name from your model snapshot
        if (stakeholder == null)
        {
            _logger.LogWarning("Stakeholder look up failed. ID: {StakeholderId} not found.", id);
            return new ServiceResponse<BusinessStakeholders>
            {
                Code = 404,
                Message = "Stakeholder record not found.",
            };
        }

        return new ServiceResponse<BusinessStakeholders>
        {
            Code = 200,
            Data = stakeholder,
            Message = "Success",
        };
    }

    // --- READ (BY BUSINESS ID) ---
    public async Task<ServiceResponse<List<BusinessStakeholders>>> GetByBusinessIdAsync(
        string businessId
    )
    {
        _logger.LogInformation(
            "Retrieving all stakeholders associated with BusinessID: {BusinessID}",
            businessId
        );

        var stakeholders = await _context
            .BusinessDirector.Where(s => s.BusinessID == businessId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();

        _logger.LogInformation(
            "Found {Count} stakeholders for BusinessID: {BusinessID}",
            stakeholders.Count,
            businessId
        );

        return new ServiceResponse<List<BusinessStakeholders>>
        {
            Code = 200,
            Data = stakeholders,
            Message = stakeholders.Any()
                ? "Success"
                : "No stakeholders found for this business identity.",
        };
    }

    // --- UPDATE ---
    public async Task<ServiceResponse<BusinessStakeholders>> UpdateStakeholderAsync(
        UpdateBusinessStakeholderDto dto
    )
    {
        _logger.LogInformation(
            "Initiating update pipeline for Stakeholder ID: {StakeholderId}",
            dto.Id
        );

        try
        {
            var stakeholder = await _context.BusinessDirector.FindAsync(dto.Id);
            if (stakeholder == null)
            {
                _logger.LogWarning(
                    "Update aborted. Stakeholder ID: {StakeholderId} does not exist.",
                    dto.Id
                );
                return new ServiceResponse<BusinessStakeholders>
                {
                    Code = 404,
                    Message = "Stakeholder record not found.",
                };
            }

            // Map updated mutable fields safely (preserving core infrastructure keys like Id, SwetcheID, BusinessID, BVN, NIN, and CreatedAt)
            stakeholder.FullName = dto.FullName;
            stakeholder.Designation = dto.Designation;
            stakeholder.SharePercentage = dto.SharePercentage;
            stakeholder.IsSignatory = dto.IsSignatory;
            stakeholder.Email = dto.Email;
            stakeholder.PhoneNumber = dto.PhoneNumber;
            stakeholder.Address = dto.Address;
            stakeholder.ShareholderType = dto.ShareholderType;
            stakeholder.Nationality = dto.Nationality;
            stakeholder.CountryOfResidence = dto.CountryOfResidence;
            stakeholder.State = dto.State;
            stakeholder.City = dto.City;
            stakeholder.ZipCode = dto.ZipCode;
            stakeholder.ProofofAddress = dto.ProofofAddress;
            stakeholder.IncorporationOfCountry = dto.IncorporationOfCountry;
            stakeholder.RegNumber = dto.RegNumber;
            stakeholder.IncoprationDate = dto.IncoprationDate;
            stakeholder.IncoprationDocs = dto.IncoprationDocs;

            _context.BusinessDirector.Update(stakeholder);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Stakeholder ID: {StakeholderId} successfully updated for BusinessID: {BusinessID}",
                stakeholder.Id,
                stakeholder.BusinessID
            );

            return new ServiceResponse<BusinessStakeholders>
            {
                Code = 200,
                Data = stakeholder,
                Message = "Stakeholder details updated successfully.",
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Critical database failure during stakeholder update context for ID: {StakeholderId}",
                dto.Id
            );
            return new ServiceResponse<BusinessStakeholders>
            {
                Code = 500,
                Message = "Internal server error processing the stakeholder update.",
            };
        }
    }

    public async Task<string> AddAdditionalBusinessAsync(AddBusinessRequestDto request)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.SwetcheID == request.SwetcheID);
        if (user == null)
            throw new Exception("Invalid SwetcheID.");

        var rcExists = await _context.Businesses.AnyAsync(b =>
            b.RegistrationNumber == request.RegistrationNumber
        );
        if (rcExists)
            throw new Exception("This Business Registration Number is already registered.");

        var newBusiness = new Business
        {
            SwetcheID = request.SwetcheID,
            BusinessName = request.BusinessName,
            RegistrationNumber = request.RegistrationNumber,
            EntityType = request.type_of_entity,
            Address = request.address,
            Activity = request.activity,
            State = request.state,
            Lga = request.lga,
            City = request.city,
            PostalCode = request.postalCode,
            IncorporationDate = request.date_of_incorporation,
            LegalBusinessName = request.LegalIdentity.BusinessName,
            LegalAddress = request.LegalIdentity.Address,
            LegalCity = request.LegalIdentity.City,
            LegalState = request.LegalIdentity.State,
            LegalCountry = request.LegalIdentity.Country,
            KYBStatus = OnboardingStatuses.PendingKYC,
            KYBStage = request.KYBStage,
            Status = "Pending Approval",
            CreatedAt = DateTime.UtcNow,
        };

        _context.Businesses.Add(newBusiness);
        await _context.SaveChangesAsync();

        return newBusiness.RegistrationNumber;
    }

    public async Task<bool> RejectBusinessAsync(string businessId, string reason)
    {
        var business = await _context.Businesses.FirstOrDefaultAsync(b =>
            b.RegistrationNumber == businessId
        );
        if (business == null)
            return false;

        var user = await _context.Users.FirstOrDefaultAsync(u => u.SwetcheID == business.SwetcheID);
        business.Status = OnboardingStatuses.Rejected;
        business.RejectionReason = reason;
        business.ReviewedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        if (user != null)
        {
            await _emailService.SendOnboardingUpdateAsync(
                user.Email,
                OnboardingStatuses.Rejected,
                reason
            );
        }

        return true;
    }

    public async Task<Business?> GetBusinessByRegistrationNumberAsync(
        string registrationNumber,
        CancellationToken ct = default
    )
    {
        // 1. Await the call and pass the CancellationToken
        var business = await _context
            .Businesses.Where(b => b.RegistrationNumber == registrationNumber)
            .FirstOrDefaultAsync(ct);

        // 2. Return the result (could be null)
        return business;
    }

    public async Task<List<BusinessFullProfileDto>> GetBusinessesBySwetcheIdAsync(string swetcheId)
    {
        // 1. Fetch Owner details
        var user = await _context
            .Users.Where(u => u.SwetcheID == swetcheId)
            .Select(u => new UserProfileResponseDto(
                u.FirstName,
                u.LastName,
                u.Email,
                u.PhoneNumber,
                u.SwetcheID,
                u.Othernames,
                u.Gender,
                u.BVN,
                u.NIN
            ))
            .FirstOrDefaultAsync();

        if (user == null)
            return new List<BusinessFullProfileDto>();

        // 2. Fetch all Businesses for this SwetcheID
        var businesses = await _context
            .Businesses.Where(b => b.SwetcheID == swetcheId)
            .ToListAsync();

        var businessIdsAsStrings = businesses.Select(b => b.RegistrationNumber.ToString()).ToList();

        // 3. Fetch all related data in bulk using the SwetcheID
        var wallets = await _context
            .WalletAccounts.Where(w => businessIdsAsStrings.Contains(w.CustomerId))
            .ToListAsync();

        var documents = await _context
            .KybDocument.Where(d => d.SwetcheID == swetcheId)
            .ToListAsync();

        // NEW: Fetch directors directly by SwetcheID
        var directors = await _context
            .BusinessDirector.Where(d => d.SwetcheID == swetcheId)
            .ToListAsync();

        // 4. Assemble the profiles
        var results = businesses
            .Select(b => new BusinessFullProfileDto
            {
                Businessinfo = new BusinessDetailDto(
                    b.Id,
                    b.BusinessName,
                    b.RegistrationNumber,
                    b.Status,
                    b.Address,
                    b.City,
                    b.Lga,
                    b.State,
                    b.EntityType,
                    b.Activity,
                    b.IncorporationDate,
                    new LegalIdentity
                    {
                        Address = b.LegalAddress,
                        BusinessName = b.LegalBusinessName,
                        City = b.City,
                        Country = b.LegalCountry,
                        State = b.LegalState,
                    },
                    b.KYBStage,
                    b.KYBStatus,
                    b.CreatedAt
                ),

                Ownerinfo = user,
                Wallet = wallets
                    .Where(w => w.CustomerId == b.Id.ToString())
                    .Select(w => new WalletDetailDto(
                        w.AccountNumber,
                        w.BankName,
                        0,
                        w.CustomerId,
                        w.CustomerName,
                        w.Currency
                    ))
                    .FirstOrDefault(),

                Documents = documents
                    .Where(d => d.RegistrationNumber == b.RegistrationNumber)
                    .Select(d => new KybDocumentDto(
                        d.DocumentType,
                        d.FileName,
                        d.StoragePath,
                        d.UploadedAt
                    ))
                    .ToList(),

                Directors = directors,
            })
            .ToList();

        return results;
    }

    public async Task<ServiceResponse<RegistrationResponseDto>> ProcessKybUploadAsync(
        KybUploadRequest request
    )
    {
        try
        {
            _logger.LogInformation(
                "Recording KYB Document for SwetcheID: {Id}, Business: {RC}",
                request.SwetcheID,
                request.RegistrationNumber
            );
            var bizdetails = await _context
                .Businesses.Where(x => x.RegistrationNumber == request.RegistrationNumber)
                .FirstOrDefaultAsync();

            var dbEntry = new KybDocument
            {
                SwetcheID = request.SwetcheID,
                DocumentType = request.DocumentType,
                FileName = request.DocumentName,
                StoragePath = request.DocumentPath,
                UploadedAt = DateTime.UtcNow,
                RegistrationNumber = request.RegistrationNumber,
            };

            _context.KybDocument.Add(dbEntry);
            bizdetails.KYBStage = request.KybStage;

            _context.Businesses.Update(bizdetails);
            await _context.SaveChangesAsync();

            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 200,
                Message = "Successful",
                Data = new RegistrationResponseDto
                {
                    SwetcheID = request.SwetcheID,
                    ResponseCode = "00",
                },
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "KYB Metadata persistence failed for SwetcheID: {Id}",
                request.SwetcheID
            );

            return new ServiceResponse<RegistrationResponseDto>
            {
                Code = 500,
                Message = "Failed to record document details",
                Data = new RegistrationResponseDto
                {
                    SwetcheID = request.SwetcheID,
                    ResponseCode = "99",
                },
            };
        }
    }
}
