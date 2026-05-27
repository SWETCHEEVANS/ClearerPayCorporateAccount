using SwetcheCorporate.Application.DTOs;

namespace SwetcheCorporate.Application.Interfaces
{
    public interface ICompanyTeamService
    {
        /// <summary>
        /// Registers or maps an invited teammate identity to a business workspace with a dynamic role.
        /// </summary>
        Task<ServiceResponse<Guid>> InviteTeamMemberAsync(
            Guid businessId,
            InviteTeamMemberDto dto,
            CancellationToken ct
        );
    }
}
