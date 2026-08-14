using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Assignment
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int number)
        {
            this.city = city;
            this.street = street;
            this.BuildingNumber = number;
        }

        public string GetFullAddress()
        {
            return $"{city}, {street}, Building {BuildingNumber}";
        }
    }
}
