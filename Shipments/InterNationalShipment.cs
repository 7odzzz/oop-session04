using Lec_4_Oop_Assigment.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment.Shipments
{
    internal class InterNationalShipment : Shipment ,ITrackable ,IInsurable
    {
        #region Fields
        private string? destinationCountry;
        private decimal customsFee;

        #endregion




        #region PROP
        public string? DestinationCountry

        {
            get { return destinationCountry; }

            set
            {

                if (string.IsNullOrWhiteSpace(value)) // Checks on null , empty , whiteSpace
                    return;

                destinationCountry = value;
            }
        }


        public decimal CustomsFee
        {
            get { return customsFee; }

            set
            {
                if (customsFee < 0)
                    return;

                customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee;  }
        }

        #endregion

        
        
        #region CTOR

        public InterNationalShipment(string? trackingCode, string? description,
                decimal weight, decimal deliveryFee, DeliveryAddress destination,
                 string? destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
           DestinationCountry = destinationCountry;
           CustomsFee = customsFee;
        }

        #endregion
        
        
        
        
        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("========= INTERTNATIONAL SHIPMENT =========");

            Console.WriteLine();

            Console.WriteLine($"Tracking Status: {GetTrackingStatus()} ");
            Console.WriteLine($"Insurance:  {CalculateInsurance()} ");

            string message = $"Tracking Code : {TrackingCode} \nDescription : {Description} \nWeight : {Weight} KG \nDelivery Fee : {DeliveryFee} EGP \nEstimated Cost : {EstimatedCost} EGP \nDestination : [ {Destination.GetFullAddress()} ] \nDestination Country: {DestinationCountry} \nCustomFees: {CustomsFee}EGP" ;
            Console.WriteLine(message);
        }

        public string GetTrackingStatus()
        {
            return $"{GetType().Name} [ {TrackingCode} ] Has Been Delivered ";
        }

        public decimal CalculateInsurance()
        {
            return  EstimatedCost * 0.12m ; 
        }
        #endregion
    }
}
