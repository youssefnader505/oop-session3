namespace oop_session3;

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment()
        : base()
    {
    }

    public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee)
        : base(trackingCode, description, weight, deliveryFee)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.#} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.#} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.#} EGP");
    }
}
