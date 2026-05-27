using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SwetcheCorporate.Application.DTOs.External
{
    public class KorapayDto { }

    public class KoraResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class AccountHolderDetails
    {
        public string AccountHolderReference { get; set; }
        public string FullName { get; set; }
        public string KycStatus { get; set; } // pending, verified, rejected
    }

    // 2. Virtual Account DTOs
    public class VirtualAccountRequestDto
    {
        public string AccountReference { get; set; }
        public string AccountName { get; set; }
        public string AccountHolderReference { get; set; }
        public string BankCode { get; set; }
        public string Currency { get; set; }
    }

    public class VirtualAccountDetails
    {
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string BankName { get; set; }
        public string AccountReference { get; set; }
        public string Status { get; set; }
    }

    public class ForeignVirtualWalletDetails
    {
        public string ServiceProvider { get; set; }
        public string AccountName { get; set; }
        public string AccountNumber { get; set; }
        public string RoutingCode { get; set; }
        public string AccountReference { get; set; }
        public string SwiftCode { get; set; }
        public string Status { get; set; }
    }

    // 3. File Upload DTO
    public class FileUploadRequest
    {
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }

    public class UploadUrlResponse
    {
        public string UploadUrl { get; set; }
        public string FileReference { get; set; }
    }

    public class AccountHolderRequest
    {
        public string First_Name { get; set; }
        public string Last_Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Type { get; set; } = "corporate";
        public string Use_Case { get; set; } = "collections";
        public string Nationality { get; set; } = "NG";
        public string Account_Holder_Reference { get; set; }
    }

    public class KycUpdateRequest
    {
        public string Reference { get; set; }
        public string Purpose { get; set; } = "kyc_document";
        public string Content_Type { get; set; }
    }

    public class KoraTransaction
    {
        public string Reference { get; set; }
        public decimal Amount { get; set; }
        public decimal Fee { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string Payment_Method { get; set; }
        public string Narration { get; set; }
        public string Customer_Name { get; set; }
        public string Customer_Email { get; set; }
        public DateTime Created_At { get; set; }

        public string Account_Number { get; set; }
        public string Transaction_Reference { get; set; }
    }

    public class KoraWebhookPayload
    {
        public string Event { get; set; }
        public KoraWebhookData Data { get; set; }
    }

    public class KoraWebhookData
    {
        public decimal Fee { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public string Currency { get; set; }
        public string Reference { get; set; }
        public string Payment_Reference { get; set; }
        public VirtualAccountDetailsContainer Virtual_Bank_Account_Details { get; set; }
    }

    public class VirtualAccountDetailsContainer
    {
        public KoraVirtualAccountInfo Virtual_Bank_Account { get; set; }
        public KoraPayerInfo Payer_Bank_Account { get; set; }
    }

    public class KoraVirtualAccountInfo
    {
        public string Account_Number { get; set; }
        public string Account_Reference { get; set; }
    }

    public class KoraPayerInfo
    {
        public string Account_Name { get; set; }
        public string Bank_Name { get; set; }
    }

    public class KoraBank
    {
        public string Name { get; set; }
        public string Code { get; set; }
        public string Country { get; set; }
    }

    public class KoraResolveRequest
    {
        public string Account_Number { get; set; }
        public string Bank_Code { get; set; }
    }

    public class KoraDisburseRequest
    {
        public string Reference { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "NGN";
        public string Narration { get; set; }
        public string Destination_Bank_Code { get; set; }
        public string Destination_Account_Number { get; set; }
        public string Customer_Name { get; set; } // The Sender/Business Name
    }
}
