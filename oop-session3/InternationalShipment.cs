namespace oop_session3;

public class InternationalShipment : Shipment
{
    public string DestinationCountry { get; set; }
    public double CustomsFee { get; set; }

    public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

    public InternationalShipment()
        : base()
    {
        DestinationCountry = string.Empty;
    }

    public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee,
        string destinationCountry, double customsFee)
        : base(trackingCode, description, weight, deliveryFee)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee,
        string destinationCountry, double customsFee, DeliveryAddress deliveryAddress)
        : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public virtual string GenerateCustomsReport()
    {
        return $"Customs report for {TrackingCode}: {DestinationCountry}, Customs Fee: {CustomsFee:0.#} EGP";
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code        : {TrackingCode}");
        Console.WriteLine($"Description           : {Description}");
        Console.WriteLine($"Weight                : {Weight:0.#} KG");
        Console.WriteLine($"Delivery Fee          : {DeliveryFee:0.#} EGP");
        Console.WriteLine($"Destination Country   : {DestinationCountry}");
        Console.WriteLine($"Customs Fee           : {CustomsFee:0.#} EGP");
        Console.WriteLine($"Estimated Cost        : {EstimatedCost:0.#} EGP");
    }
}
