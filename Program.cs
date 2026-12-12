using Lec_4_Oop_Assigment.Interfaces;
using Lec_4_Oop_Assigment.Shipments;




namespace Lec_4_Oop_Assigment
{
    internal class Program
    {
         static void Main(string[] args)
        {

            #region Part 01 Theoretical Q
            // Q1) Abstraction

            // a) Abstraction: is partialy implemented class , blue print class that can have abstract and not abstract members
            // b) because abstraction provides reuseability , security , and it supports inheritance (os) , Closed for modification



            // Q2) Abstract Class VS interface

            // A)

            // Abstract is we said it's partialy implemented class that have abstract - non abstract members , private members and methods
            // it has CTOR , Fields , Prop , methods and every child class must implement the abstraced methods aw fields 
            // class can inherit only one {Abstract} class  (Multiple inheritance is not provided in c#)

            // Interface : Contract , or Signatures for prop , Methods , Cannot have fields , CTOR ; Members, methods are public by default
            // Class can implements many interfaces



            // B)

            // I would choose interface if i want diffrent behaviors in the implemented class (you can {move - turn - show - play}) Behaviors

            // Abstact i use it when i have shared resources between every child For Example
            //  Employee (Childs  {parttime - intern - fullEmployee - Manager}) All of this has same Basic data like [Salary] for example
            //  so i use abstract to allow every child to have their own data with their behaviors depending 3ala ba3d {Tigthly coupled not loosely} because  


            // C)

            // No , Class Cannot inherit from multiple abstract classes because c# doesnt support multiple inheritance
            // Yes , it can implement many interfaces because it implements not consider inherting
            #endregion






             #region Part 02 Practical 

            #region Test Logic
            //standardShipment.PrintShipment();
            //interNationalShipment.PrintShipment();

            /*StandardShipment? standardShipment01 = null;*/

            //DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo Center");
            //deliveryCenter.AddShipment(standardShipment);
            //deliveryCenter.AddShipment(interNationalShipment);

            //deliveryCenter.PrintTrackingStatuses();
            //deliveryCenter.PrintInsurable();

            //DeliveryReport deliveryReport = new DeliveryReport();

            //deliveryReport.PrintInsurance(interNationalShipment);
            //deliveryReport.PrintShipment(interNationalShipment);


            //Console.WriteLine(standardShipment.GetTrackingStatus()); // :/
            //Console.WriteLine(standardShipment.CalculateInsurance()); // :/
            //standardShipment.PrintShipment();
            //interNationalShipment.PrintShipment(); 
            #endregion


            #region Objects

            DeliveryAddress deliveryAddress = new DeliveryAddress(12, "5TH SETTLEMENT", "EL NARGES 2");
            DeliveryAddress deliveryAddress01 = new DeliveryAddress(43, "MADENT NASR", "HASSAN MAMOUN 2");
            DeliveryAddress deliveryAddress02 = new DeliveryAddress(95, "EL-TAHRIR", "TAHRIR ROAD");


            DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo Center");



            StandardShipment standardShipment = new StandardShipment("SHA-150", "Ipad", 1m, 500m, deliveryAddress);
            ExpressShipment expressShipment = new ExpressShipment("SHA-200", "LAPTOP", 2.5m, 2700m, deliveryAddress01, 4665m);
            InterNationalShipment interNationalShipment = new InterNationalShipment("SHA-300", "PLAY STATION 5", 10m, 1250m, deliveryAddress02, "CAIRO-MADINTY", 42_000m);

            #endregion


            #region Adding Shipment to DC

            //Added All Shipment to DC
            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(interNationalShipment);

            #endregion



            Console.WriteLine("=====================================");
            Console.WriteLine(deliveryCenter.CenterName);
            Console.WriteLine("=====================================");
            Console.WriteLine();


            //Printed the whole shipment details {Tracking - insurance}
            deliveryCenter.PrintAllShipments(); //-----



            #region Example of printing {tracking status - insurance}
            //ANother Way of printing
            //Console.WriteLine("Tracking Status:\n");
            //deliveryCenter.PrintTrackingStatuses(); 

            //Same
            //Console.WriteLine("----------------------------------");
            //Console.WriteLine("Insurance Cost:\n");
            //deliveryCenter.PrintInsurable(); 
            #endregion


            #region Printing by ITrackable ARR
            ITrackable[] shipments = new ITrackable[]
               {
                standardShipment ,
                expressShipment ,
                interNationalShipment
               };

            Console.WriteLine("----------------");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("----------------");

            foreach (ITrackable shipment in shipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
                Console.WriteLine();
            }

            #endregion


            #region Printing BY IInsurance ARR

            IInsurable[] shipments01 = new IInsurable[]
           {
                standardShipment ,
                expressShipment ,
                interNationalShipment
           };



            Console.WriteLine("----------------");
            Console.WriteLine("Insurable Costs");
            Console.WriteLine("----------------");

            foreach (IInsurable shipment in shipments)
            {
                Console.WriteLine($"Assurance of {shipment.GetType().Name}: [{shipment.CalculateInsurance()}] EGP");
                Console.WriteLine();
            } 
            #endregion




            #endregion






        }
    }
}
