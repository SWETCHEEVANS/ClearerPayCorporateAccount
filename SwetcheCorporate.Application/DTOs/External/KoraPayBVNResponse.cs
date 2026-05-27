// Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class Address
    {
        public object town { get; set; }
        public object lga { get; set; }
        public object state { get; set; }
        public object street { get; set; }
    }

    public class Data
    {
        public string reference { get; set; }
        public string id { get; set; }
        public string id_type { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public object middle_name { get; set; }
        public string date_of_birth { get; set; }
        public string phone_number { get; set; }
        public string gender { get; set; }
        public object enrollment_branch { get; set; }
        public object enrollment_institution { get; set; }
        public string registration_date { get; set; }
        public string nin { get; set; }
        public object level_of_account { get; set; }
        public Address address { get; set; }
        public object title { get; set; }
        public object marital_status { get; set; }
        public object lga_of_origin { get; set; }
        public object other_mobile { get; set; }
        public object state_of_origin { get; set; }
        public object watch_listed { get; set; }
        public object name_on_card { get; set; }
        public string image { get; set; }
        public Validation validation { get; set; }
        public string requested_by { get; set; }
    }

    public class DateOfBirth
    {
        public string value { get; set; }
        public bool match { get; set; }
    }

    public class FirstName
    {
        public string value { get; set; }
        public bool match { get; set; }
    }

    public class LastName
    {
        public string value { get; set; }
        public bool match { get; set; }
    }

    public class KoraPayBVNResponse
    {
        public bool status { get; set; }
        public string message { get; set; }
        public Data data { get; set; }
    }

    public class Selfie
    {
        public string value { get; set; }
        public bool match { get; set; }
    }

    public class Validation
    {
        public FirstName first_name { get; set; }
        public LastName last_name { get; set; }
        public DateOfBirth date_of_birth { get; set; }
        public Selfie selfie { get; set; }
    }

