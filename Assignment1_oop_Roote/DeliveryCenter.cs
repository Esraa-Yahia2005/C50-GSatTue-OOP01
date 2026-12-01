
using System;

namespace Assignment1_oop_Roote
{
    #region Part02 Q5

    public struct DeliveryCenter
    {
        private Shipment_2[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment_2[10];
        }

        public Shipment_2 this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment_2 this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment_2 shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }
    }

    #endregion
}
