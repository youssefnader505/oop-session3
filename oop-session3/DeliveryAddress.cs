namespace oop_session3;

public class DeliveryAddress
{
    public string Street { get; set; }
    public string City { get; set; }
    public string Country { get; set; }
    public string PostalCode { get; set; }

    public DeliveryAddress()
    {
        Street = string.Empty;
        City = string.Empty;
        Country = string.Empty;
        PostalCode = string.Empty;
    }

    public DeliveryAddress(string street, string city, string country, string postalCode)
    {
        Street = street;
        City = city;
        Country = country;
        PostalCode = postalCode;
    }
}
