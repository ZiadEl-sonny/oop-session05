using oop_session02.Delivery;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02.Shipments
{
    internal abstract partial class Shipment
    {
     
        private static int TotalShipmentsCreated;
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; private set; }
        public string TrackingCode
        {
            get
            { return trackingCode; }
            private set
            {
                if (!string.IsNullOrEmpty(value))
                { trackingCode = value; }
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    
            weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public abstract decimal EstimatedCost { get; }
        
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            TotalShipmentsCreated++;
        }
        public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");
            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Invalid Description");
            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than 0");
            if (deliveryFee <= 0)
                throw new ArgumentException("Delivery Fee must be greater than 0");
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
        }
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
      
        public Shipment CopyShipment()
        {
            return (Shipment)MemberwiseClone();
               
        }
        
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(
            Destination.City,
            Destination.Street,
            Destination.BuildingNumber);
            return copy;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            UpdateWeight(newWeight + packingWeight);
        }
        public abstract void PrintShipment();
        protected void PrintBaseDetails()
        {
            PrintRow("Tracking Code", TrackingCode);
            PrintRow("Description", Description);
            PrintRow("Weight", $"{Weight} KG");
            PrintRow("Delivery Fee", $"{DeliveryFee} EGP");
        }
        protected static void PrintRow(string label, string value, int width = 14)
        {
            Console.WriteLine($"{label.PadRight(width)}: {value}");
        }

        static partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
}
