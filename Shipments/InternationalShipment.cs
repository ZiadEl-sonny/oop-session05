using oop_session02.Delivery;
using oop_session04.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02.Shipments
{

    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (string.IsNullOrWhiteSpace(destinationCountry))
                throw new ArgumentException("Destination Country is required.");
            if (customsFee < 0)
                throw new ArgumentException("Customs Fee cannot be negative.");
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            PrintInternationalDetails();
        }
        protected void PrintInternationalDetails()
        {
            PrintRow("Tracking Code", TrackingCode, 23);
            PrintRow("Description", Description, 23);
            PrintRow("Weight", $"{Weight} KG", 23);
            PrintRow("Delivery Fee", $"{DeliveryFee} EGP", 23);
            
        PrintRow("Destination Country", DestinationCountry, 23);
            PrintRow("Customs Fee", $"{CustomsFee} EGP", 23);
            PrintRow("Estimated Cost", $"{EstimatedCost} EGP", 23);
        }
        public override string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        public virtual string GenerateCustomsReport()
        {
            return $"Customs report for {TrackingCode} to {DestinationCountry} - Customs Fee: {CustomsFee} EGP";
        }
    }
}