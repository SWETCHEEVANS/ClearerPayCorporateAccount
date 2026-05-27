namespace SwetcheCorporate.Application.DTOs.External
{
    public class IdcheckRequest
    {
        public required string id { get; set; }
        public required string registration_type { get; set; }
    }
    public class IdcheckRequestDto
    {
        public required string id { get; set; }
        public required string registration_type { get; set; }
        public required bool verification_consent { get; set; }
    }
}
