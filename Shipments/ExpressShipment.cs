using Lec_4_Oop_Assigment.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment.Shipments
{
    internal class ExpressShipment : Shipment ,ITrackable ,IInsurable
    {

        #region Fields
        public decimal extraFee;

        #endregion



        #region PROP

        public decimal ExtraFee
        {
            get { return extraFee; }

            set
            {
                if (value < 0)
                    return;
                extraFee = value;
            }
        }


        public override decimal EstimatedCost
        { 
            get { return DeliveryFee + (Weight * 5) + ExtraFee;} 
        }

        #endregion

        
        #region CTOR
        public ExpressShipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        #endregion

        
        
        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("========= EXPRESS SHIPMENT =========");
            
            Console.WriteLine();

            Console.WriteLine($"Tracking Status: {GetTrackingStatus()} ");

            Console.WriteLine($"Insurance:  {CalculateInsurance()} ");

            string message = $"Tracking Code : {TrackingCode} \nDescription : {Description} \nWeight : {Weight} KG \nDelivery Fee : {DeliveryFee} EGP \nEstimated Cost : {EstimatedCost} EGP \nDestination : [ {Destination.GetFullAddress()} ] \nExtraFee: {ExtraFee}";

            Console.WriteLine(message);

        }

        public string GetTrackingStatus()
        {
            return $"{GetType().Name} [ {TrackingCode} ] Is Out OF Delivery";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.8m;
        }
        #endregion
    }
}
