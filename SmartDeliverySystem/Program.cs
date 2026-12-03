
using System;

namespace SmartDeliverySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Question 5: Create DeliveryCenter

            Console.Write("Enter Delivery Center Name: ");

            string centerName = Console.ReadLine() ?? "Main Center";

            DeliveryCenter center = new DeliveryCenter(centerName);


            // Create Delivery Addresses

            DeliveryAddress address1 = new DeliveryAddress();

            address1.City = "Cairo";
            address1.Street = "Nasr City";


            DeliveryAddress address2 = new DeliveryAddress();

            address2.City = "Giza";
            address2.Street = "Dokki";


            DeliveryAddress address3 = new DeliveryAddress();

            address3.City = "Alexandria";
            address3.Street = "Smouha";


            // Create StandardShipment

            StandardShipment standard = new StandardShipment(
                "STD001",
                100m,
                2m,
                address1
            );


            // Create ExpressShipment

            ExpressShipment express = new ExpressShipment(
                "EXP001",
                100m,
                2m,
                address2,
                20m
            );


            // Create InternationalShipment

            InternationalShipment international = new InternationalShipment(
                "INT001",
                100m,
                2m,
                address3,
                "UAE",
                30m
            );


            // Question 4: Demonstrate Class Relationships

            Shipment shipment1 = standard;

            Shipment shipment2 = express;

            Shipment shipment3 = international;


            // Calculate Delivery Fees

            shipment1.CalculateDeliveryFee();

            shipment2.CalculateDeliveryFee();

            shipment3.CalculateDeliveryFee();


            // Add Shipments

            center.AddShipment(shipment1);

            center.AddShipment(shipment2);

            center.AddShipment(shipment3);


            // Display All Shipments

            Console.WriteLine();

            Console.WriteLine("All Shipments:");

            center.PrintAllShipments();


            // Remove Shipment

            Console.WriteLine();

            Console.Write("Enter Tracking Code to Remove: ");

            string trackingCode = Console.ReadLine() ?? "";

            bool result = center.RemoveShipment(trackingCode);


            if (result)
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }


            // Display Remaining Shipments

            Console.WriteLine();

            Console.WriteLine("Remaining Shipments:");

            center.PrintAllShipments();

        }
    }
}
