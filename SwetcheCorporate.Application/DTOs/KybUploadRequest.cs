namespace SwetcheCorporate.Application.DTOs;

public class KybUploadRequest
{
    public string SwetcheID { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty; // Added
    public string DocumentType { get; set; } = string.Empty;
    public string DocumentName { get; set; } = string.Empty; // Added
    public string DocumentPath { get; set; } = string.Empty; // Added
    public int KybStage { get; set; } 
}

public class Base64FileDto
{
    public string FileName { get; set; }     // e.g., "cac_cert.pdf"
    public string Base64Content { get; set; } // The actual encoded string
    public string ContentType { get; set; }   // e.g., "application/pdf"
}