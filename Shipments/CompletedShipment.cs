using oop_session02;
using oop_session02.Shipments;
using oop_session04.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03.Shipments
{

    internal sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintBaseDetails();
            PrintRow("Estimated Cost", $"{EstimatedCost} EGP");
            PrintRow("Status", "Delivered");
        }
        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
