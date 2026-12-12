using Lec_4_Oop_Assigment.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine( shipment.GetTrackingStatus() );
        }


        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine( shipment.CalculateInsurance() );
        }

    }
}
