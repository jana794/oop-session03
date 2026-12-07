public sealed class CompletedShipment : Shipment
{
    protected override string ShipmentType
    {
        get { return "Completed Shipment"; }
    }

    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    protected override void PrintExtraDetails()
    {
    }
}