namespace SwetcheCorporate.Application.DTOs.External;

 public class KoraPayIdentityResponse
    {
        public bool status { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }
    public class Affiliate
    {
        public string name { get; set; }
        public object brand_name { get; set; }
        public object short_name { get; set; }
        public string company_number { get; set; }
        public string country { get; set; }
    }

    public class CentralIndexKeyRegister
    {
        public string cik { get; set; }
        public string entity_type { get; set; }
        public string sic { get; set; }
        public string sic_description { get; set; }
        public string name { get; set; }
        public string ein { get; set; }
        public string description { get; set; }
        public string website { get; set; }
        public string investor_website { get; set; }
        public List<string> tickers { get; set; }
        public string state_of_incorporation { get; set; }
        public string business_address_street_1 { get; set; }
        public string mailing_address_city { get; set; }
        public object business_address_street_2 { get; set; }
        public string business_address_city { get; set; }
        public string business_address_state_or_country { get; set; }
        public string business_address_zip_code { get; set; }
        public string business_address_state_or_country_description { get; set; }
        public string phone_number { get; set; }
        public List<FormerName> former_names { get; set; }
    }

    public class CompanyContactPerson
    {
        public Contacts contacts { get; set; }
        public string name { get; set; }
    }

    public class Contacts
    {
        public List<string> email { get; set; }
        public List<string> phone { get; set; }
    }

    public class Data
    {
        public string reference { get; set; }
        public string id { get; set; }
        public string id_type { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string phone_number { get; set; }
        public object search_business_name { get; set; }
        public object former_name { get; set; }
        public object brand_name { get; set; }
        public string registration_number { get; set; }
        public string registry_number { get; set; }
        public string vat_number { get; set; }
        public DateTime registration_date { get; set; }
        public DateTime registration_submission_date { get; set; }
        public object date_dissolved { get; set; }
        public string tin { get; set; }
        public object jtb_tin { get; set; }
        public object tax_office { get; set; }
        public object website_email { get; set; }
        public string type_of_entity { get; set; }
        public string activity { get; set; }
        public string address { get; set; }
        public string state { get; set; }
        public string lga { get; set; }
        public string city { get; set; }
        public string branch_address { get; set; }
        public object head_office_address { get; set; }
        public string objectives { get; set; }
        public string company_status { get; set; }
        public DateTime last_updated_at { get; set; }
        public string share_capital_in_words { get; set; }
        public string paid_share_capital { get; set; }
        public string subscribed_share_capital { get; set; }
        public string shares_value { get; set; }
        public string activity_description { get; set; }
        public string shares_issued { get; set; }
        public object parent_country { get; set; }
        public List<CompanyContactPerson> company_contact_persons { get; set; }
        public string country { get; set; }
        public List<KeyPersonnel> key_personnel { get; set; }
        public List<object> activities { get; set; }
        public List<LegalEntityIdentifierRegister> legal_entity_identifier_register { get; set; }
        public List<CentralIndexKeyRegister> central_index_key_register { get; set; }
        public List<Filing> filings { get; set; }
        public List<Affiliate> affiliates { get; set; }
        public string search_term { get; set; }
        public string requested_by { get; set; }
    }

    public class Filing
    {
        public string date { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public object status { get; set; }
        public object type_code { get; set; }
    }

    public class FormerName
    {
        public DateTime from { get; set; }
        public DateTime to { get; set; }
        public string name { get; set; }
    }

    public class KeyPersonnel
    {
        public string name { get; set; }
        public string designation { get; set; }
        public bool? is_corporate { get; set; }
        public DateTime? appointed_on { get; set; }
        public object resigned_on { get; set; }
        public string shares_type { get; set; }
        public string shares_value { get; set; }
        public string shares_count { get; set; }
        public string occupation { get; set; }
        public string nationality { get; set; }
        public object birth_year { get; set; }
        public object birth_month { get; set; }
        public object birth_date { get; set; }
        public object date_of_birth { get; set; }
        public string gender { get; set; }
        public string address { get; set; }
        public string country_of_residence { get; set; }
        public string number { get; set; }
        public string is_foreign { get; set; }
        public string document_type { get; set; }
        public object document_issued_by { get; set; }
        public object document_issued_on { get; set; }
        public string document_number { get; set; }
        public string email { get; set; }
        public string phone_number { get; set; }
        public string status { get; set; }
        public List<object> companies { get; set; }
    }

    public class LegalEntityIdentifierRegister
    {
        public string legal_entity_identifier_code { get; set; }
        public string legal_name { get; set; }
        public string legal_first_address_line { get; set; }
        public string legal_additional_address_line_1 { get; set; }
        public string legal_additional_address_line_2 { get; set; }
        public string legal_additional_address_line_3 { get; set; }
        public string legal_address_city { get; set; }
        public string legal_address_region { get; set; }
        public string legal_address_country { get; set; }
        public string legal_address_postal_code { get; set; }
        public string registration_authority_id { get; set; }
        public string registration_authority_entity_id { get; set; }
        public string legal_jurisdiction { get; set; }
        public string entity_category { get; set; }
        public string initial_registration_date { get; set; }
        public string registration_last_update_date { get; set; }
        public string registration_next_renewal_date { get; set; }
        public string registration_managing_lou { get; set; }
        public string registration_validation_sources { get; set; }
        public string validation_authority_id { get; set; }
        public string validation_authority_entity_id { get; set; }
        public string entity_status { get; set; }
        public string status { get; set; }
    }

   

