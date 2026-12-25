namespace oop_session3;

public class StandardShipment : Shipment
{
    public StandardShipment()
        : base()
    {
    }

    public StandardShipment(string trackingCode, string description, double weight, double deliveryFee)
        : base(trackingCode, description, weight, deliveryFee)
    {
    }

    public StandardShipment(string trackingCode, string description, double weight, double deliveryFee,
        DeliveryAddress deliveryAddress)
        : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.#} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.#} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.#} EGP");
    }
}
