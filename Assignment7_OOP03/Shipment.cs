using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6_OOP02
{
    public class Shipment
    {
        // Private Fields

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;


        // TrackingCode Property (Read Only)

        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }
        }


        // Description Property (Read / Write)

        public string Description
        {
            get
            {
                return _description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }


        // Weight Property (Read / Write)

        public decimal Weight
        {
            get
            {
                return _weight;
            }

            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }


        // DeliveryFee Property (Private Setter)

        public decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }


        // Destination Property

        public DeliveryAddress Destination { get; private set; }


        // EstimatedCost Calculated Property

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }


        // First Constructor

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }


        // Second Constructor
        // Receives All Shipment Information

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            _trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "UNKNOWN"
                : trackingCode;

            _description = string.IsNullOrWhiteSpace(description)
                ? "Unknown"
                : description;

            _weight = weight > 0 ? weight : 1m;

            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            Destination = destination;
        }


        // UpdateDeliveryFee Method

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                Weight = (decimal)newWeight;
            }
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = (decimal)(newWeight + extraPackingWeight);
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Weight        : " + Weight + " KG");
            Console.WriteLine("Delivery Fee  : " + DeliveryFee + " EGP");
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}
