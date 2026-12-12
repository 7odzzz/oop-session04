using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_4_Oop_Assigment.Shipments
{
    internal abstract class Shipment
    {
        #region Fields

        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;

        #endregion




        #region Properties
        public DeliveryAddress Destination { get; set; } 

        public string? TrackingCode 
        {
            get 
            {
                return trackingCode;
            }

            private set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                trackingCode = value;
            }
        }

        public string? Description
        {
            get
            {
                return description;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                description = value;
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value < 0)
                    return;
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value < 0)
                    return;
                deliveryFee = value;
            }
        }

        public abstract decimal EstimatedCost { get;  }  // Read only

        #endregion


        #region CTOR
        //public Shipment() 
        //{ }
        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress(); //default address
        }

        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : this(trackingCode) // init with default values
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;

        }

        #endregion


        #region Mehtods
        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee > 0 ? newFee : DeliveryFee;

        public abstract void PrintShipment();


        // version 1 : replaces the weight
        public bool WeightUpdate(Shipment shipment, decimal newWeight)
        {
            if (shipment is null || newWeight < 0)
            {
                Console.WriteLine("Weight is not updated");
                return false;
            }

            decimal oldWeight = shipment.Weight;
            shipment.Weight = newWeight;
            Console.WriteLine($"Weight Updated From {oldWeight} KG To {newWeight} KG");
            return true;
        }


        // overloaded method by orderring
        // version 2 : adds the packing weight
        public bool WeightUpdate(decimal packingWeight, Shipment shipment)
        {
            if (shipment is null || packingWeight < 0)
            {
                Console.WriteLine("PackingWeight is not updated");
                return false;
            }

            shipment.Weight += packingWeight;
            Console.WriteLine($"Weight After adding the extra packing weight {shipment.Weight}");
            return true;
        }


        #endregion



    }
}
