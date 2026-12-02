/*Q1 -- A -- Because DeliveryAddress is a struct (value type),
 copying it creates a completely independent copy,
 so modifying the copy does not affect the original variable.
-------------------------------------------------------------------
Q1 -- B -- Because Customer is a class (reference type),
copying it copies the reference pointing to the same object in memory,
so modifying the object through one variable is visible/affects the other variable pointing to that same object.
-------------------------------------------------------------------
*/

/* Q2 -- A -- The fields are public, exposing internal data to direct, 
  uncontrolled modification from outside the class
-------------------------------------------------------------------
 Q2 -- B -- The fields are private, encapsulating the internal data and 
  providing controlled access through public methods or properties
 */

using System;

namespace SmartDeliverySystem
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int Number;

        public DeliveryAddress(string city, string street, int Number)
        {
            City = city;
            Street = street;
            Number = Number;
        }

        public string GetFullAddress()
        {
            return $"{Number} {Street}, {City}";
        }
    }

    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = trackingCode;
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Tahrir Street", 1);
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            trackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[10];

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                Console.Write("TrackingCode: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string desc = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("DeliveryFee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                Console.Write("Number: ");
                int Num = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, Num);
                Shipment shipment = new Shipment(code, desc, weight, fee, address);

                center.AddShipment(shipment);
                Console.WriteLine("Shipment successfully.");
            }

            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipment();
                }
            }

            Console.Write("Enter code to search: ");
            string searchCode = Console.ReadLine();

            Shipment found = center[searchCode];
            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode}");
                Console.WriteLine(found.Description);
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

        }
    }
}
