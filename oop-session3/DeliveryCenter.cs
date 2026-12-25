namespace oop_session3;

public class DeliveryCenter
{
    private readonly List<Shipment> shipments = new();

    public Driver? Driver { get; set; }

    public Shipment[] Shipments => shipments.ToArray();

    public void AddShipment(Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);
        shipments.Add(shipment);
    }

    public bool RemoveShipment(Shipment shipment)
    {
        return shipments.Remove(shipment);
    }

    public bool RemoveShipment(string trackingCode)
    {
        Shipment? shipment = shipments.Find(item =>
            item.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase));

        return shipment is not null && shipments.Remove(shipment);
    }

    public bool RemoveShipment(int index)
    {
        if (index < 0 || index >= shipments.Count)
        {
            return false;
        }

        shipments.RemoveAt(index);
        return true;
    }

    public Shipment this[int index] => shipments[index];

    public Shipment this[string trackingCode]
    {
        get
        {
            return shipments.Find(item =>
                item.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                ?? throw new KeyNotFoundException($"Shipment '{trackingCode}' was not found.");
        }
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
        }
    }
}
