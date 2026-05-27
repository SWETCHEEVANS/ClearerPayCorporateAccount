namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class TazapayEntityResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public TazapayEntityData data { get; set; }
    }

    public class TazapayEntityData
    {
        public string approval_status { get; set; }
        public string approval_status_description { get; set; }
        public DateTime approved_at { get; set; }
        public DateTime created_at { get; set; }
        public string description { get; set; }
        public List<Document> documents { get; set; }
        public string email { get; set; }
        public string id { get; set; }
        public Metadata metadata { get; set; }
        public string name { get; set; }
        public string @object { get; set; }
        public string on_behalf_of { get; set; }
        public string onboarding_package_url { get; set; }
        public object operating_address { get; set; }
        public List<object> pending_documents { get; set; }
        public Phone phone { get; set; }
        public List<string> purpose_of_use { get; set; }
        public string reference_id { get; set; }
        public RegistrationAddress registration_address { get; set; }
        public string registration_date { get; set; }
        public string registration_number { get; set; }
        public object rejected_at { get; set; }
        public string relationship { get; set; }
        public List<object> representatives { get; set; }
        public Individual individual { get; set; }
        public TransactionProfile transaction_profile { get; set; }
        public object source_of_wealth { get; set; }
        public string statement_descriptor { get; set; }
        public bool submit { get; set; }
        public DateTime submitted_at { get; set; }
        public string tax_id { get; set; }
        public string type { get; set; }
        public string vertical { get; set; }
        public string website { get; set; }
    }

    public class EmploymentDetails
    {
        public string employer_name { get; set; }
        public string designation { get; set; }
    }

   

}