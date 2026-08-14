namespace OOP_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01

            #region Q1
            //    public struct deliveryaddress
            //{
            //    public string city;
            //    public string street;
            //}

            /////a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            ////The original is not affected Since it's a struct (Value Type) a completely independent copy is made
            ///

            ///  public class ccustomer
            ///        {
            ///          public string name;
            ///}

            ///b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            ///The original is affected Since it's a class (Reference Type), both variables point to the same object in memory

            #endregion

            #region Q2
            //a
            //Public fields expose internal implementation details directly to external code
            //b
            //Data Protection: Private fields hide data from direct outside manipulation
            //Controlled Access: Public properties act as guards to read or write data safely
            //Validation Enforcement: Setters can block invalid values before they are saved

            #endregion


            #endregion

            #region Part2

            DeliveryAddress address = new DeliveryAddress("New York", "Main Street", 123);

            DeliveryAddress address2 = address; // Copying the struct
            address2.city = "Los Angeles"; // Modifying the copy
            address2.street = "Sunset Boulevard";
            address2.BuildingNumber = 456;

            Console.WriteLine(address.GetFullAddress());
            Console.WriteLine(address2.GetFullAddress());

            DeliveryCenter center = new DeliveryCenter();


            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                double weight = ReadDouble("Weight: ");

                double fee = ReadDouble("Delivery Fee: ");

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                int bldgNum = ReadInt("Building Number: ");


                DeliveryAddress address3 = new DeliveryAddress(city, street, bldgNum);
                Shipment newShipment = new Shipment(code, desc, weight, fee, address3);

                center.AddShipment(newShipment);
                Console.WriteLine("\nShipment added successfully.\n");
            }


            Console.WriteLine("--- All Shipments");
            for (int i = 0; i < 3; i++)
            {
                var s = center[i];
                if (s != null)
                    Console.Write(s.ToString());
            }


            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();


            Shipment foundShipment = center[searchCode];


            if (foundShipment != null)
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}\n");
            }
            else
            {
                Console.WriteLine("Shipment not found.\n");
            }

            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;


            copiedAddress.street = "Makram Ebeid Street";
            copiedAddress.BuildingNumber = 20;


            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
            Console.ReadLine();

            // Local helper functions for robust input parsing
            double ReadDouble(string prompt)
            {
                double value;
                while (true)
                {
                    Console.Write(prompt);
                    var input = Console.ReadLine();
                    if (double.TryParse(input, out value))
                        return value;
                    Console.WriteLine("Invalid number. Please enter a valid numeric value.");
                }
            }

            int ReadInt(string prompt)
            {
                int value;
                while (true)
                {
                    Console.Write(prompt);
                    var input = Console.ReadLine();
                    if (int.TryParse(input, out value))
                        return value;
                    Console.WriteLine("Invalid integer. Please enter a valid whole number.");
                }
            }
        }
    }

            #endregion

}
    
