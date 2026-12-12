using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment
{
    internal class DeliveryAddress
    {

        public string? City { get; set; }
        public string? Street { get; set; }

        public int BuildingNumber { get; set; }


        public DeliveryAddress() 
        {
            City = null;  
            Street = null;
            BuildingNumber = 0;
        }
        public DeliveryAddress(int buildingNumber, string? city, string? street)
        {
            BuildingNumber = buildingNumber;
            City = city;
            Street = street;
        }



        public string GetFullAddress()
        {
            return $"City: {City} -- Street: {Street} -- BuildingNumber: {BuildingNumber}";
        }



    }
}