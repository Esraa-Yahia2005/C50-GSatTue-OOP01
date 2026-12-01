namespace Assignment1_oop_Roote
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Q1
            //Consider the following code: a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            DeliveryAddress deliveryAddress1=new DeliveryAddress();
            deliveryAddress1.City = "Tanta";
            DeliveryAddress deliveryAddress2=new DeliveryAddress();
            deliveryAddress2 = deliveryAddress1;
            Console.WriteLine(deliveryAddress1.City);
            Console.WriteLine(deliveryAddress2.City);

            deliveryAddress2.City = "Cairo";
            Console.WriteLine(deliveryAddress1.City);
            Console.WriteLine(deliveryAddress2.City);
            #endregion


            #region Part01 Q1.b
            //b)  What happens when a Customer variable is copied into another variable and one variable modifies the object
            customer customer1 = new customer();
            customer1.Name = "Ahmed";
            customer customer2 = customer1;
            Console.WriteLine(customer1.Name);
            Console.WriteLine(customer2.Name);

            customer2.Name = "Mohamed";
            Console.WriteLine(customer1.Name);
            Console.WriteLine(customer2.Name);
            #endregion  

            //Part02 Q1:

            DeliveryAddress_2 address1 = new DeliveryAddress_2("Tanta", "El Bahr", 10);

            DeliveryAddress_2 address2 = address1;

            address2.City = "Cairo";
            address2.Street = "Nasr City";
            address2.BuildingNumber = 20;

            Console.WriteLine("Original Address:");
            Console.WriteLine(address1.GetFullAddress());

            Console.WriteLine("Copied Address:");
            Console.WriteLine(address2.GetFullAddress());

            //Part02 Q2:
            DeliveryAddress_2 address = new DeliveryAddress_2("Tanta", "El Bahr", 10);

            Shipment_2 shipment1 = new Shipment_2("SH1001");

            Shipment_2   shipment2 = new Shipment_2(
                "SH1002",
                "Laptop",
                3,
                100,
                address
            );

            shipment1.PrintShipment();
            shipment2.PrintShipment();
            shipment2.UpdateDeliveryFee(150);
            shipment2.PrintShipment();


        }
    }
}
