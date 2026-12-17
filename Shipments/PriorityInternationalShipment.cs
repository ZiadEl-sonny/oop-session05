using oop_session02;
using oop_session02.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03.Shipments
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(
             string trackingCode,
             string description,
             decimal weight,
             decimal deliveryFee,
             DeliveryAddress destination,
             string destinationCountry,
             decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Priority International Shipment");
            Console.WriteLine();
            PrintInternationalDetails();
        }

        // sealed override : no class below PriorityInternationalShipment can override it again.
        public sealed override string GenerateCustomsReport()
        {
            return $"Priority customs report for {TrackingCode} to {DestinationCountry} - Customs Fee: {CustomsFee} EGP (fast clearance)";
        }
    }
}
