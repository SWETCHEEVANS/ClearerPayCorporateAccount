namespace SwetcheCorporate.Application.DTOs.Tazapay
{
    public class CreateEntityRequest
    {
        public string SwetcheID { get; set; }
        public string BusinessID { get; set; }
        public TazapayEntityRequest details { get; set; }
    }
    public class TazapayEntityRequest
    {
        public string name { get; set; }
        public string type { get; set; }
        public string email { get; set; }
        public string description { get; set; }
        public RegistrationAddress registration_address { get; set; }
        public OperatingAddress operating_address { get; set; }
        public EntityPhone phone { get; set; }
        public string tax_id { get; set; }
        public string vertical { get; set; }
        public string website { get; set; }
        public string registration_number { get; set; }
        public string registration_date { get; set; }
        public bool submit { get; set; }
        public string statement_descriptor { get; set; }
        public List<Representative> representatives { get; set; }
        public Individual individual { get; set; }
        public TransactionProfile transaction_profile { get; set; }
        public List<Document> documents { get; set; }
        public string reference_id { get; set; }
        public string metadata { get; set; }
        public string relationship { get; set; }
        public List<string> purpose_of_use { get; set; }
        public string onboarding_package_url { get; set; }
        public string on_behalf_of { get; set; }
    }
    
    public class SourceOfFunds
    {
        public string primary_source { get; set; }
        public string description { get; set; }
    }

    public class TransactionProfile
    {
        public int monthly_expected_transactions_value { get; set; }
        public int monthly_expected_transaction_volume { get; set; }
        public List<string> expected_transaction_countries { get; set; }
        public List<string> expected_transaction_currencies { get; set; }
        public string customer_risk { get; set; }
    }

      public class EntityAddress
    {
        public string line1 { get; set; }
        public string line2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string postal_code { get; set; }
    }

    public class Document
    {
        public string type { get; set; }
        public string sub_type { get; set; }
        public string tag { get; set; }
        public string description { get; set; }
        public string file_name { get; set; }
        public string url { get; set; }
    }

    public class Individual
    {
        public NationalIdentificationNumber national_identification_number { get; set; }
        public string date_of_birth { get; set; }
        public string nationality { get; set; }
        public Profession profession { get; set; }
        public SourceOfFunds source_of_funds { get; set; }
    }

    public class Issuer
    {
        public string country { get; set; }
        public string state { get; set; }
    }

    public class NationalIdentificationNumber
    {
        public string type { get; set; }
        public string number { get; set; }
        public Issuer issuer { get; set; }
        public string expiration { get; set; }
        public string country_of_citizenship { get; set; }
    }

    public class OperatingAddress
    {
        public string line1 { get; set; }
        public string line2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string postal_code { get; set; }
    }

    public class EntityPhone
    {
        public string calling_code { get; set; }
        public string number { get; set; }
    }

    public class Profession
    {
        public string occupation { get; set; }
        public string isco_code { get; set; }
        public string industry { get; set; }
        public string employment_status { get; set; }
    }

    public class RegistrationAddress
    {
        public string line1 { get; set; }
        public string line2 { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string country { get; set; }
        public string postal_code { get; set; }
    }

    public class Representative
    {
        public string first_name { get; set; }
        public string date_of_birth { get; set; }
        public string nationality { get; set; }
        public int ownership_percentage { get; set; }
        public List<object> roles { get; set; }
        public string last_name { get; set; }
        public EntityAddress address { get; set; }
        public EntityPhone phone { get; set; }
        public List<Document> documents { get; set; }
    }


   
}
