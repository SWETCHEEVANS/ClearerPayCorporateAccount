namespace SwetcheCorporate.Application.DTOs.External;

public class KoraPayNINResponse
{
    public bool status { get; set; }
    public string message { get; set; }
    public NINData data { get; set; }
}

public class Address
{
    public string town { get; set; }
    public string lga { get; set; }
    public string state { get; set; }
    public string street { get; set; }
}

public class NINData
{
    public string reference { get; set; }
    public string id { get; set; }
    public string id_type { get; set; }
    public string first_name { get; set; }
    public string last_name { get; set; }
    public string middle_name { get; set; }
    public string date_of_birth { get; set; }
    public string phone_number { get; set; }
    public Address address { get; set; }
    public string email { get; set; }
    public string birth_state { get; set; }
    public string birth_lga { get; set; }
    public string birth_country { get; set; }
    public string next_of_kin_state { get; set; }
    public string religion { get; set; }
    public string gender { get; set; }
    public string image { get; set; }
    public string signature { get; set; }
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

public class Selfie
{
    public string value { get; set; }
    public bool match { get; set; }
    public int confidence_rating { get; set; }
}

public class Validation
{
    public FirstName first_name { get; set; }
    public LastName last_name { get; set; }
    public DateOfBirth date_of_birth { get; set; }
    public Selfie selfie { get; set; }
}
