public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
        System.Console.WriteLine();
        System.Console.WriteLine(shipment.GetShipmentType() + " Printed Successfully.");
    }
}