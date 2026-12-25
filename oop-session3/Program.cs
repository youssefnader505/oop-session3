namespace oop_session3;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
        DeliveryCenter deliveryCenter = new DeliveryCenter
        {
            Driver = driver
        };

        Console.WriteLine($"Driver : {deliveryCenter.Driver.FullName}");
        Console.WriteLine();
        Console.WriteLine("------------------------------------------");
        Console.WriteLine();

        StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80)
        {
            DeliveryAddress = new DeliveryAddress("10 Tahrir Street", "Cairo", "Egypt", "11511")
        };

        ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30)
        {
            DeliveryAddress = new DeliveryAddress("25 Nile Street", "Cairo", "Egypt", "11511")
        };

        InternationalShipment international = new InternationalShipment(
            "SH003", "Television", 8, 120, "Germany", 100)
        {
            DeliveryAddress = new DeliveryAddress("5 Berlin Road", "Berlin", "Germany", "10115")
        };

        deliveryCenter.AddShipment(standard);
        deliveryCenter.AddShipment(express);
        deliveryCenter.AddShipment(international);

        deliveryCenter.PrintAllShipments();

        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Printing Using DeliveryHelper...");
        Console.WriteLine();

        Shipment[] shipments = [standard, express, international];

        foreach (Shipment shipment in shipments)
        {
            DeliveryHelper.PrintShipmentDetails(shipment);
        }

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Updating Weight...");
        Console.WriteLine();

        Console.WriteLine($"Original Weight : {standard.Weight:0.#} KG");
        standard.UpdateWeight(5);
        Console.WriteLine($"Updated Weight : {standard.Weight:0.#} KG");
        standard.UpdateWeight(5, 0.5);
        Console.WriteLine($"Updated Weight After Packing : {standard.Weight:0.#} KG");

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Printing Using Shipment[]...");
        Console.WriteLine();

        Shipment[] mixedShipments =
        {
            new StandardShipment("SH004", "Headphones", 1, 50),
            new ExpressShipment("SH005", "Tablet", 2.5, 70, 25),
            new InternationalShipment("SH006", "Camera", 4, 100, "France", 75)
        };

        foreach (Shipment shipment in mixedShipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
        }

        Console.WriteLine("==========================================");

        // CompletedShipment is sealed, so no class can inherit from it.
        CompletedShipment completedShipment = new CompletedShipment("SH007", "Monitor", 6, 90);

        // PriorityInternationalShipment overrides and seals InternationalShipment.GenerateCustomsReport().
        PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
            "SH008", "Medical Equipment", 12, 150, "Canada", 160);
        Console.WriteLine(priorityShipment.GenerateCustomsReport());

        Console.WriteLine($"Completed shipment: {completedShipment.TrackingCode}");
    }
}
