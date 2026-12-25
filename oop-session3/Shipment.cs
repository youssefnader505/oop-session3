namespace oop_session3;

public class Shipment
{
    public string TrackingCode { get; set; }
    public string Description { get; set; }
    public double Weight { get; set; }
    public double DeliveryFee { get; set; }
    public DeliveryAddress DeliveryAddress { get; set; }

    public DeliveryAddress Address
    {
        get => DeliveryAddress;
        set => DeliveryAddress = value;
    }

    public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

    public Shipment()
        : this(string.Empty, string.Empty, 0, 0)
    {
    }

    public Shipment(string trackingCode, string description, double weight, double deliveryFee)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        DeliveryAddress = new DeliveryAddress();
    }

    public Shipment(string trackingCode, string description, double weight, double deliveryFee,
        DeliveryAddress deliveryAddress)
        : this(trackingCode, description, weight, deliveryFee)
    {
        DeliveryAddress = deliveryAddress ?? new DeliveryAddress();
    }

    public void UpdateWeight(double weight)
    {
        Weight = weight;
    }

    public void UpdateWeight(double weight, double extraPackingWeight)
    {
        Weight = weight + extraPackingWeight;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Shipment");
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.#} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.#} EGP");
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.#} EGP");
    }
}
