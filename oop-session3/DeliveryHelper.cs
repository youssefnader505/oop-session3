namespace oop_session3;

public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        ArgumentNullException.ThrowIfNull(shipment);

        TextWriter originalOutput = Console.Out;

        try
        {
            Console.SetOut(TextWriter.Null);
            shipment.PrintShipment();
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        string shipmentName = shipment switch
        {
            StandardShipment => "Standard",
            ExpressShipment => "Express",
            InternationalShipment => "International",
            _ => shipment.GetType().Name.Replace("Shipment", string.Empty)
        };

        Console.WriteLine($"{shipmentName} Shipment Printed Successfully.");
    }
}
