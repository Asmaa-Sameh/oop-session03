using Assignment6_OOP02;

namespace Assignment7_OOP03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Main Center") { Driver = driver };

            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir", 1));
            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Cairo", "Nasr City", 2), 30m);
            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Main Street", 3), "Germany", 100m);

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Driver : " + center.Driver.FullName + "\n");
            center.PrintAllShipments();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine("Original Weight : " + standard.Weight + " KG");
            standard.UpdateWeight(5);
            Console.WriteLine("Updated Weight  : " + standard.Weight + " KG");
            standard.UpdateWeight(5, 0.5);
            Console.WriteLine("Updated Weight After Packing : " + standard.Weight + " KG");

            Console.WriteLine("\n==========================================\n");
            Console.WriteLine("Printing Using Shipment[]...\n");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }
            Console.WriteLine("\n==========================================");

            // CompletedShipment is sealed, so another class cannot inherit from it.
            CompletedShipment completed = new CompletedShipment(
                "SH004", "Books", 1m, 40m, new DeliveryAddress("Cairo", "Garden City", 4));
            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2m, 150m, new DeliveryAddress("Paris", "Central Road", 5), "France", 75m);
            priority.GenerateCustomsReport();
        }
    }
}
