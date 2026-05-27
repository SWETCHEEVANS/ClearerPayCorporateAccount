using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Domain.Entities;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface IAdminManagementService
    {
        Task<ServiceResponse<List<Business>>> GetAdminCustomerDirectoryAsync(
            string? statusFilter,
            CancellationToken ct
        );
    }
}