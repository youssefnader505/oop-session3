namespace oop_session3;

public class ExpressShipment : Shipment
{
    public double ExtraFee { get; set; }

    public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public ExpressShipment()
        : base()
    {
    }

    public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee,
        double extraFee)
        : base(trackingCode, description, weight, deliveryFee)
    {
        ExtraFee = extraFee;
    }

    public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee,
        double extraFee, DeliveryAddress deliveryAddress)
        : base(trackingCode, description, weight, deliveryFee, deliveryAddress)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.#} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.#} EGP");
        Console.WriteLine($"Extra Fee     : {ExtraFee:0.#} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.#} EGP");
    }
}
