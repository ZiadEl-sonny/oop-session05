using oop_session02.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session03.Delivery
{
    internal class DeliveryHelper
    {
        // One call, and whichever override matches the object's real type runs automatically.
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }
}
