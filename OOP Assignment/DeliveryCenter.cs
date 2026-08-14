using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments = new Shipment[3];
        private int currentCount = 0;


        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < currentCount)
                    return shipments[index];
                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < currentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return default;
            }
        }


        public void AddShipment(Shipment shipment)
        {
            if (currentCount < shipments.Length)
            {
                shipments[currentCount] = shipment;
                currentCount++;
            }
        }
    }
}
