using Lec_4_Oop_Assigment.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment.Shipments
{
    internal class StandardShipment : Shipment , ITrackable , IInsurable
    {

        #region PROP
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        #endregion




        #region CTOR
        public StandardShipment(string? trackingCode, string? description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {}

        #endregion

        #region MEthods
        public override void PrintShipment()
        {
            Console.WriteLine("========= STANDARD SHIPMENT =========");
            Console.WriteLine();

            Console.WriteLine($"Tracking Status: {GetTrackingStatus()} ");
            Console.WriteLine($"Insurance:  {CalculateInsurance()} ");
            string message = $"Tracking Code : {TrackingCode} \nDescription : {Description} \nWeight : {Weight} KG \nDelivery Fee : {DeliveryFee} EGP \nEstimated Cost : {EstimatedCost} EGP \nDestination : [ {Destination.GetFullAddress()} ]";
            Console.WriteLine(message);

        }

        public decimal CalculateInsurance()
        {
            return  EstimatedCost * 0.5m ;
        }

        public string GetTrackingStatus()
        {
            return $"{GetType().Name} [ {TrackingCode} ] Is READY" ;
        }

        #endregion
    }
}
