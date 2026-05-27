using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SwetcheCorporate.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DocumentsController : Controller
    {
        private readonly ILogger<DocumentsController> _logger;
        private readonly IConfiguration _config;
        private readonly string _connectionString;
        private readonly string _containerName = "documents";

        public DocumentsController(
            IConfiguration configuration,
            ILogger<DocumentsController> logger
        )
        {
            _config = configuration;
            _connectionString = _config["AzureStorage:ConnectionString"];
            _logger = logger;
        }

        [HttpGet("upload-url")]
        public IActionResult GetUploadUrl([FromQuery] string fileName)
        {
            string connectionString = _config["AzureStorage:ConnectionString"];
            string containerName = "documents";

            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(
                containerName
            );
            containerClient.CreateIfNotExists();

            string uniqueFileName = $"{Guid.NewGuid()}-{fileName}";
            BlobClient blobClient = containerClient.GetBlobClient(uniqueFileName);

            BlobSasBuilder sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = uniqueFileName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(5),
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Create | BlobSasPermissions.Write);
            Uri sasUri = blobClient.GenerateSasUri(sasBuilder);
            return Ok(new { uploadUrl = sasUri.ToString(), fileUrl = blobClient.Uri.ToString() });
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadDocument(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            BlobServiceClient blobServiceClient = new BlobServiceClient(_connectionString);
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(
                _containerName
            );
            await containerClient.CreateIfNotExistsAsync();

            string uniqueFileName = $"{Guid.NewGuid()}-{file.FileName}";
            BlobClient blobClient = containerClient.GetBlobClient(uniqueFileName);
            var blobHttpHeaders = new BlobHttpHeaders
            {
                ContentType = file.ContentType, // "image/jpeg", "image/png", etc.
            };

            using (var stream = file.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, blobHttpHeaders);
            }

            return Ok(new { fileUrl = blobClient.Uri.ToString() });
        }
    }
}
