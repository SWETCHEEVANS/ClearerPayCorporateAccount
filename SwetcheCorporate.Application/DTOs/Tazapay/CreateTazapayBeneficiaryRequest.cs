namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class CreateTazapayBeneficiaryRequest
    {
        public string account_id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string email { get; set; }
        public string tax_id { get; set; }
        public DestinationDetails destination_details { get; set; }
        public Address address { get; set; }
        public Phone phone { get; set; }
        public string nationality { get; set; }
    }

    public class CreateTazapayBeneficiaryResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public BeneficiaryResponseData data { get; set; }
    }

    public class BeneficiaryResponseData
    {
        public Address address { get; set; }
        public DateTime created_at { get; set; }
        public string destination { get; set; }
        public DestinationDetails destination_details { get; set; }
        public List<object> documents { get; set; }
        public string email { get; set; }
        public string id { get; set; }
        public object metadata { get; set; }
        public string name { get; set; }
        public string @object { get; set; }
        public Phone phone { get; set; }
        public string tax_id { get; set; }
        public string type { get; set; }
    }


    public class GetTazapayBeneficiaryResponse
    {
        public Address address { get; set; }
        public DateTime created_at { get; set; }
        public string destination { get; set; }
        public DestinationDetails destination_details { get; set; }
        public List<object> documents { get; set; }
        public string email { get; set; }
        public string id { get; set; }
        public Metadata metadata { get; set; }
        public string name { get; set; }
        public string @object { get; set; }
        public Phone phone { get; set; }
        public string tax_id { get; set; }
        public string type { get; set; }
    }

}
