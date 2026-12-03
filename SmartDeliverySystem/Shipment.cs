
using System;

namespace SmartDeliverySystem
{
    // Question 1: Shipment Class

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
    }

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public decimal BasePrice { get; set; }
        public decimal Weight { get; set; }
        public decimal DeliveryFee { get; set; }
        public DeliveryAddress Destination { get; set; }

        public Shipment(
            string trackingCode,
            decimal basePrice,
            decimal weight,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            BasePrice = basePrice;
            Weight = weight;
            Destination = destination;
        }

        public virtual void CalculateDeliveryFee()
        {
            DeliveryFee = BasePrice + (Weight * 5m);
        }

        public virtual void PrintShipmentDetails()
        {
            CalculateDeliveryFee();

            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Base Price: " + BasePrice);
            Console.WriteLine("Weight: " + Weight);
            Console.WriteLine("Delivery Fee: " + DeliveryFee);
            Console.WriteLine("City: " + Destination.City);
            Console.WriteLine("Street: " + Destination.Street);
        }
    }


    // Question 2.1: StandardShipment

    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            decimal basePrice,
            decimal weight,
            DeliveryAddress destination)
            : base(trackingCode, basePrice, weight, destination)
        {
        }
    }


    // Question 2.2: ExpressShipment

    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(
            string trackingCode,
            decimal basePrice,
            decimal weight,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, basePrice, weight, destination)
        {
            ExtraFee = extraFee;
        }

        public override void CalculateDeliveryFee()
        {
            base.CalculateDeliveryFee();

            DeliveryFee += ExtraFee;
        }

        public override void PrintShipmentDetails()
        {
            base.PrintShipmentDetails();

            Console.WriteLine("Extra Fee: " + ExtraFee);
        }
    }


    // Question 2.3: InternationalShipment

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(
            string trackingCode,
            decimal basePrice,
            decimal weight,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, basePrice, weight, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override void CalculateDeliveryFee()
        {
            base.CalculateDeliveryFee();

            DeliveryFee += CustomsFee;
        }

        public override void PrintShipmentDetails()
        {
            base.PrintShipmentDetails();

            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
        }
    }
}
