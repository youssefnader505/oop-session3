namespace oop_session3;

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment()
        : base()
    {
    }

    public PriorityInternationalShipment(string trackingCode, string description, double weight,
        double deliveryFee, string destinationCountry, double customsFee)
        : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee)
    {
    }

    public sealed override string GenerateCustomsReport()
    {
        return $"Priority customs report for {TrackingCode}: {DestinationCountry}, Customs Fee: {CustomsFee:0.#} EGP";
    }
}
