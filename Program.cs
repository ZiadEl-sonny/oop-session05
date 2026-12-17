using oop_session02;
using oop_session02.Delivery;
using oop_session02.Shipments;
using oop_session03.Delivery;
using oop_session04.Contracts;
using oop_session04.Delivery;
using oop_session05.Shipments;
using oop_session05.Utilities;

namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region  Theoretical Questions

            #region Object Copying
            //a) What happens when you assign one object variable to another object variable?
            //-Only the reference is copied, not the object
            //-Both variables end up pointing at the same object in memory
            //-There is still one object, now reachable through two names
            //b) Does assigning one object to another create a new object? Explain.
            //-No. No constructor runs and no memory is allocated for a second object
            //-The second variable receives the address of the first object, so a change
            // made through either variable is seen through the other
            //c) What is the difference between copying an object and copying its reference?
            //-Copying a reference: a second variable for the same object, one object total
            //-Copying an object: a second, independent object holding the same values,
            // and each one can be changed without touching the other
            #endregion
            #region Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?
            //-A new object whose value-type members are copied field by field
            //-Its reference-type members are not copied, the new object receives the
            // same references the original holds
            //b) What is a Deep Copy?
            //-A new object where every reference-type member is copied as well
            //-The copy ends up with its own separate objects, nothing is shared
            //c) What happens to reference-type members when a Shallow Copy is created?
            //-They are shared. Original and copy point at the same object
            //-Changing that object through the copy also changes it for the original
            //d) What happens to reference-type members when a Deep Copy is created?
            //-They are duplicated into new objects owned by the copy
            //-Changing the copy's object leaves the original's object untouched
            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //-When two shipments must be able to keep different delivery addresses
            //-With a shallow copy, editing the copied shipment's address silently
            // rewrites the original shipment's address, because it is the same object
            #endregion
            #region Static Members
            //a) What is a static field, and how is it different from an instance field?
            //-A static field belongs to the type itself: one copy for the whole program
            //-An instance field belongs to each object: a separate copy per object
            //-All objects share the static field, so changing it through one is seen by all
            //b) What is a static method? Can a static method directly access instance members?
            //-A method that belongs to the type and is called on the type, not on an object
            //-No. It has no "this", so there is no object to read instance members from
            //-It can only use static members, or instance members of an object passed to it
            //c) What is a static constructor, and when is it executed?
            //-A constructor that initializes the static members of the type
            //-It runs once, automatically, before the type is used for the first time
            // (first object created or first static member used)
            //-It takes no parameters and cannot be called manually
            //d) What is a static class? Can you create an object from a static class?
            //-A class that cannot be instantiated and holds only static members
            //-No. "new" on it is a compile error, it is used as a container of helpers
            #endregion

            #region Extension Methods
            //a) What is an Extension Method?
            //-A static method that can be called with instance-method syntax on the type
            // of its first parameter, without changing that type
            //b) What keyword must be used in the first parameter of an extension method?
            //-The "this" modifier, written before the type of the first parameter
            //c) Where must an extension method be declared?
            //-In a static class, at namespace scope, not nested inside another class
            //-The namespace of that class must be imported where the method is used
            //d) Can an extension method access private members of the class it extends?
            //-No. It is a separate class, so it only reaches the public members
            #endregion
            #region Partial Classes and Partial Methods
            //a) What is a Partial Class?
            //-One class whose definition is split across several files
            //-The compiler merges the parts into a single type at compile time
            //b) Why would a developer split one class into multiple files?
            //-To keep a large class readable, one concern per file
            //-To separate generated code from hand-written code
            //-To let more than one developer work on the same class without conflicts
            //c) What is a Partial Method?
            //-A method declared in one part of a partial class with only a signature,
            // and optionally implemented in another part of the same class
            //-The declaration is what allows the class to call it
            //d) What happens if a declared partial method has no implementation?
            //-The program still compiles. The compiler removes the declaration and
            // every call to it, so the call simply does nothing at run time
            #endregion
            #endregion


            #region Main
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();
            // The first use of the Shipment type runs its static constructor here, once.
            oop_session02.Shipments.Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            DeliveryAddress standardAddress = new DeliveryAddress("Cairo", "Abbas El Akkad", 12);
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, standardAddress);
            standard.Status = TrackingStatus.InTransit;
            Console.WriteLine("Standard Shipment Created");
            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "El Haram", 25);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, expressAddress, 30);
            express.Status = TrackingStatus.OutForDelivery;
            Console.WriteLine("Express Shipment Created");
            DeliveryAddress internationalAddress = new DeliveryAddress("Alexandria", "Corniche", 7);
            InternationalShipment international = new InternationalShipment(
            "SH003", "Television", 8, 120, internationalAddress, "Germany", 100);
            international.Status = TrackingStatus.Delivered;
            Console.WriteLine("International Shipment Created");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
           
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            oop_session02.Shipments.Shipment shipment1 = standard;
          
            oop_session02.Shipments.Shipment shipment2 = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
           
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");
            Console.WriteLine();
            
            oop_session02.Shipments.Shipment copiedShipment = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment : {copiedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, copiedShipment)}");
            Console.WriteLine();
       
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();
            oop_session02.Shipments.Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine();
            bool sameShallowAddress = ReferenceEquals(shipment1.Destination, shallowCopy.Destination);
            Console.WriteLine($"Same DeliveryAddress Object : {sameShallowAddress}");
            Console.WriteLine();
          
            shipment1.Destination.City = "Cairo";
          
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();
            oop_session02.Shipments.Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine();
            bool sameDeepAddress = ReferenceEquals(shipment1.Destination, deepCopy.Destination);
            Console.WriteLine($"Same DeliveryAddress Object : {sameDeepAddress}");
            Console.WriteLine();
            
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            oop_session02.Shipments.Shipment[] allShipments = { standard, express, international };
            foreach (oop_session02.Shipments.Shipment shipment in allShipments)
            {
                Console.WriteLine(shipment.GetSummary());
            }
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");
            Console.WriteLine();
           

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            standard.UpdateTrackingStatus(TrackingStatus.OutForDelivery);
            Console.WriteLine();
            // 7. Static Class
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {oop_session02.Shipments.Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            express.UpdateTrackingStatus(TrackingStatus.Delivered);
            Console.WriteLine();

            #endregion
        }
    }
}
