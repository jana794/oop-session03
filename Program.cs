using System;

class Program
{
    static void PrintLine()
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 42));
        Console.WriteLine();
    }

    static void Main()
    {
        Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");

        DeliveryCenter center = new DeliveryCenter("Cairo Center");
        center.Driver = driver;

        StandardShipment standard = new StandardShipment(
            "SH001", "Laptop", 3m, 80m,
            new DeliveryAddress("Cairo", "Tahrir", 10));

        ExpressShipment express = new ExpressShipment(
            "SH002", "Mobile Phone", 2m, 60m,
            new DeliveryAddress("Alexandria", "Cornishe", 5),
            30m);

        InternationalShipment international = new InternationalShipment(
            "SH003", "Television", 8m, 120m,
            new DeliveryAddress("Berlin", "Main Street", 8),
            "Germany", 100m);

        center.AddShipment(standard);
        center.AddShipment(express);
        center.AddShipment(international);

        center.PrintAllShipments();

        PrintLine();
        Console.WriteLine("Printing Using DeliveryHelper...");

        for (int i = 0; i < center.Count; i++)
        {
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(center[i]);
        }

        PrintLine();
        Console.WriteLine("Updating Weight...");
        Console.WriteLine();
        Console.WriteLine("Original Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5m);
        Console.WriteLine();
        Console.WriteLine("Updated Weight : " + standard.Weight + " KG");

        standard.UpdateWeight(5m, 0.5m);
        Console.WriteLine();
        Console.WriteLine("Updated Weight After Packing : " + standard.Weight + " KG");

        PrintLine();
        Console.WriteLine("Printing Using Shipment[]...");

        PriorityInternationalShipment priority = new PriorityInternationalShipment(
            "SH004", "Camera", 1m, 90m,
            new DeliveryAddress("Paris", "Rue 1", 3),
            "France", 50m);

        CompletedShipment completed = new CompletedShipment(
            "SH005", "Book", 1m, 30m,
            new DeliveryAddress("Cairo", "Nasr City", 12));

        Shipment[] allShipments = new Shipment[5];
        allShipments[0] = standard;
        allShipments[1] = express;
        allShipments[2] = international;
        allShipments[3] = priority;
        allShipments[4] = completed;

        foreach (Shipment s in allShipments)
        {
            Console.WriteLine();
            s.PrintShipment();
        }

        PrintLine();
        Console.WriteLine("Sealed Class and Sealed Method...");
        Console.WriteLine();

        InternationalShipment reference = priority;
        reference.GenerateCustomsReport();
        international.GenerateCustomsReport();

        Console.WriteLine();
        Console.WriteLine("CompletedShipment is sealed, so no class can inherit from it.");
        Console.WriteLine("PriorityInternationalShipment.GenerateCustomsReport() is sealed, so it cannot be overridden again.");
    }
}
