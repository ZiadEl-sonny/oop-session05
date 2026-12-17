using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05.Shipments
{
    internal enum TrackingStatus
    {

InTransit,
        OutForDelivery,
        Delivered
    }

    internal abstract partial class Shipment
    {
      
        public TrackingStatus Status { get; set; }
 
        partial void OnTrackingStatusChanged(string newStatus);
        public void UpdateTrackingStatus(TrackingStatus newStatus)
        {
            Status = newStatus;

            OnTrackingStatusChanged(GetStatusText());
        }
        public string GetStatusText()
        {
            switch (Status)
            {
                case TrackingStatus.InTransit:
                    return "In Transit";
                case TrackingStatus.OutForDelivery:
                    return "Out For Delivery";
                case TrackingStatus.Delivered:
                    return "Delivered";
                default:
                    return Status.ToString();
            }
        }
        public virtual string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {GetStatusText()}.";
        }
    }
}

