
using System;

namespace SmartDeliverySystem
{
    // Question 3: DeliveryCenter Class

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment[] shipments;

        private int shipmentCount;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;

            shipments = new Shipment[20];

            shipmentCount = 0;
        }

        // AddShipment

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || shipmentCount >= 20)
            {
                return false;
            }

            shipments[shipmentCount] = shipment;

            shipmentCount++;

            return true;
        }

        // RemoveShipment

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipmentCount - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipmentCount - 1] = null;

                    shipmentCount--;

                    return true;
                }
            }

            return false;
        }

        // PrintAllShipments

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center: " + CenterName);

            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine("----------------------");

                shipments[i].PrintShipmentDetails();
            }
        }
    }
}
