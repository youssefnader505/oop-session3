using System.Globalization;

namespace oop_session3;

internal class Program
{
    private static void Main()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("Delivery Center");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        Driver driver = ReadDriver();
        DeliveryCenter deliveryCenter = new DeliveryCenter
        {
            Driver = driver
        };

        HashSet<string> trackingCodes = new(StringComparer.OrdinalIgnoreCase);
        StandardShipment standard = ReadStandardShipment(trackingCodes);
        ExpressShipment express = ReadExpressShipment(trackingCodes);
        InternationalShipment international = ReadInternationalShipment(trackingCodes);

        deliveryCenter.AddShipment(standard);
        deliveryCenter.AddShipment(express);
        deliveryCenter.AddShipment(international);

        Console.WriteLine();
        Console.WriteLine($"Driver : {driver.FullName}");
        Console.WriteLine();
        Console.WriteLine("------------------------------------------");
        Console.WriteLine();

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

        Console.WriteLine($"Original Weight : {standard.Weight:0.##} KG");
        double updatedWeight = ReadPositiveNumber("Enter the new shipment weight in KG: ");
        standard.UpdateWeight(updatedWeight);
        Console.WriteLine($"Updated Weight : {standard.Weight:0.##} KG");

        double extraPackingWeight = ReadNonNegativeNumber("Enter the extra packing weight in KG: ");
        standard.UpdateWeight(updatedWeight, extraPackingWeight);
        Console.WriteLine($"Updated Weight After Packing : {standard.Weight:0.##} KG");

        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine();
        Console.WriteLine("Printing Using Shipment[]...");
        Console.WriteLine();

        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
            Console.WriteLine();
        }

        Console.WriteLine("==========================================");

        // CompletedShipment is sealed, so no class can inherit from it.
        CompletedShipment completedShipment = new CompletedShipment(
            standard.TrackingCode, standard.Description, standard.Weight, standard.DeliveryFee);

        // PriorityInternationalShipment overrides and seals InternationalShipment.GenerateCustomsReport().
        PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
            international.TrackingCode, international.Description, international.Weight,
            international.DeliveryFee, international.DestinationCountry, international.CustomsFee);
        Console.WriteLine(priorityShipment.GenerateCustomsReport());
        Console.WriteLine($"Completed shipment: {completedShipment.TrackingCode}");
    }

    private static Driver ReadDriver()
    {
        Console.WriteLine("Enter driver details");
        int driverId = ReadPositiveInteger("Driver ID: ");
        string fullName = ReadName("Full name: ");
        string phoneNumber = ReadPhoneNumber("Phone number: ");
        return new Driver(driverId, fullName, phoneNumber);
    }

    private static StandardShipment ReadStandardShipment(HashSet<string> trackingCodes)
    {
        Console.WriteLine();
        Console.WriteLine("Enter standard shipment details");
        string trackingCode = ReadTrackingCode(trackingCodes);
        string description = ReadRequiredText("Description: ");
        double weight = ReadPositiveNumber("Weight in KG: ");
        double deliveryFee = ReadNonNegativeNumber("Delivery fee in EGP: ");
        return new StandardShipment(trackingCode, description, weight, deliveryFee, ReadAddress());
    }

    private static ExpressShipment ReadExpressShipment(HashSet<string> trackingCodes)
    {
        Console.WriteLine();
        Console.WriteLine("Enter express shipment details");
        string trackingCode = ReadTrackingCode(trackingCodes);
        string description = ReadRequiredText("Description: ");
        double weight = ReadPositiveNumber("Weight in KG: ");
        double deliveryFee = ReadNonNegativeNumber("Delivery fee in EGP: ");
        double extraFee = ReadNonNegativeNumber("Extra fee in EGP: ");
        return new ExpressShipment(trackingCode, description, weight, deliveryFee, extraFee, ReadAddress());
    }

    private static InternationalShipment ReadInternationalShipment(HashSet<string> trackingCodes)
    {
        Console.WriteLine();
        Console.WriteLine("Enter international shipment details");
        string trackingCode = ReadTrackingCode(trackingCodes);
        string description = ReadRequiredText("Description: ");
        double weight = ReadPositiveNumber("Weight in KG: ");
        double deliveryFee = ReadNonNegativeNumber("Delivery fee in EGP: ");
        string destinationCountry = ReadName("Destination country: ");
        double customsFee = ReadNonNegativeNumber("Customs fee in EGP: ");
        return new InternationalShipment(trackingCode, description, weight, deliveryFee,
            destinationCountry, customsFee, ReadAddress());
    }

    private static DeliveryAddress ReadAddress()
    {
        Console.WriteLine("Delivery address");
        string street = ReadRequiredText("Street: ");
        string city = ReadName("City: ");
        string country = ReadName("Country: ");
        string postalCode = ReadPostalCode("Postal code: ");
        return new DeliveryAddress(street, city, country, postalCode);
    }

    private static string ReadTrackingCode(HashSet<string> existingCodes)
    {
        while (true)
        {
            string code = ReadRequiredText("Tracking code: ");
            if (code.Length > 30 || code.Any(character =>
                    !char.IsLetterOrDigit(character) && character is not '-' and not '_'))
            {
                Console.WriteLine("Use letters, numbers, hyphens, or underscores (max 30 characters).");
                continue;
            }

            if (existingCodes.Add(code))
            {
                return code;
            }

            Console.WriteLine("That tracking code is already in use. Enter a unique code.");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = ReadLine().Trim();
            if (value.Length is > 0 and <= 100)
            {
                return value;
            }

            Console.WriteLine(value.Length == 0
                ? "This value is required."
                : "This value must be 100 characters or fewer.");
        }
    }

    private static string ReadName(string prompt)
    {
        while (true)
        {
            string value = ReadRequiredText(prompt);
            if (value.Length <= 100 && value.All(character =>
                    char.IsLetter(character) || char.IsWhiteSpace(character) || character is '-' or '\'' or '.'))
            {
                return value;
            }

            Console.WriteLine("Enter a name using letters, spaces, hyphens, apostrophes, or periods (max 100 characters).");
        }
    }

    private static string ReadPhoneNumber(string prompt)
    {
        while (true)
        {
            string value = ReadRequiredText(prompt);
            int digitCount = value.Count(char.IsDigit);
            bool validCharacters = value.All(character =>
                char.IsDigit(character) || character is '+' or '-' or '(' or ')' or ' ');

            if (validCharacters && digitCount is >= 7 and <= 15 &&
                (value.Count(character => character == '+') == 0 || value[0] == '+'))
            {
                return value;
            }

            Console.WriteLine("Enter a valid phone number with 7 to 15 digits. An optional + may appear at the start.");
        }
    }

    private static string ReadPostalCode(string prompt)
    {
        while (true)
        {
            string value = ReadRequiredText(prompt);
            if (value.Length <= 12 && value.All(character =>
                    char.IsLetterOrDigit(character) || character is '-' or ' '))
            {
                return value;
            }

            Console.WriteLine("Use letters, numbers, spaces, or hyphens (max 12 characters).");
        }
    }

    private static int ReadPositiveInteger(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(ReadLine(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a whole number greater than zero.");
        }
    }

    private static double ReadPositiveNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double value) &&
                double.IsFinite(value) && value > 0)
            {
                return value;
            }

            Console.WriteLine("Enter a valid number greater than zero.");
        }
    }

    private static double ReadNonNegativeNumber(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(ReadLine(), NumberStyles.Float, CultureInfo.CurrentCulture, out double value) &&
                double.IsFinite(value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Enter a valid number greater than or equal to zero.");
        }
    }

    private static string ReadLine()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException("No more console input is available.");
    }
}
