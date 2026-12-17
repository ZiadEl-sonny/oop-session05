using oop_session04.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04.Delivery
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            // StandardShipment -> "Standard Shipment"
            string label = shipment.GetType().Name.Replace("Shipment", " Shipment");

            Console.WriteLine($"{label} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}
