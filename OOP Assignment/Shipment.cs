using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private double deliveryFee;
        public string TrackingCode
        {
            get { return trackingCode; }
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

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }
        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "UNKNOWN";
            this.description = !string.IsNullOrWhiteSpace(description) ? description : "No Description";
            this.weight = weight > 0 ? weight : 1.0;
            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 10.0;
            Destination = destination;
        }
        public override string ToString()
        {
            return $"---Tracking Code:\n{TrackingCode} Description:\n{Description} Weight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nDestination: {Destination.GetFullAddress()}\nEstimated Cost: {EstimatedCost} EGP\n";
        }
    }
}
