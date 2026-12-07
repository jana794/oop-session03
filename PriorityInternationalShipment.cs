using System;

public class PriorityInternationalShipment : InternationalShipment
{
    protected override string ShipmentType
    {
        get { return "Priority International Shipment"; }
    }

    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine("Priority Customs Report for " + TrackingCode + " to " + DestinationCountry);
    }
}