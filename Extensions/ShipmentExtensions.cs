using oop_session05.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session05.Extensions
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.GetStatusText()}";
        }
        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.Status == TrackingStatus.Delivered;
        }
    }
}
