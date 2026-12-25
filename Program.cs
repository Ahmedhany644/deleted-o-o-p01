namespace oop1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question_1
            // Question 1
            // Consider the following code:
            // public struct DeliveryAddress { public string City; public string Street; }
            // public class Customer { public string Name; }
            // a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object?

            //SOLUTION

            // a) DeliveryAddress is a struct (value type), so copying it creates a completely independent COPY of the data.
            //    Modifying the copy does NOT affect the original.
            // b) Customer is a class (reference type), so copying the variable copies only the REFERENCE.
            //    Both variables point to the same object, so a change made through one variable
            //    is visible through the other.

            #endregion

            #region question_2
            // Question 2
            // Consider the following class:
            // public class Shipment { public string Description; public double Weight; public decimal DeliveryFee; }
            // a) Identify at least three problems with this design from an encapsulation perspective.
            // b) How can private fields and public properties improve this design?

            //SOLUTION

            // a) 1. All fields are public, so anyone can change them directly with no control.
            //    2. No validation: Weight or DeliveryFee can be negative or zero, Description can be null or empty.
            //    3. No read-only protection: nothing stops outside code from changing data that should be fixed
            //       (like a tracking code) or restricted (like the fee).
            //    4. The internal representation is exposed, so changing a field's type or name later breaks every
            //       class that uses it.
            //    5. Derived values (like the estimated cost) have no place to be calculated safely.

            // b) - Private fields hide the data, and public properties become the only way to reach it.
            //    - The setter can validate the value and reject invalid data.
            //    - We can make a property read-only (no setter) or restrict it (private setter).
            //    - We can add calculated properties (EstimatedCost).
            //    - We can change the internal implementation later without breaking the code that uses the properties.

            #endregion

            #region practical_DeliveryAddress
            // 1. Create a DeliveryAddress struct with:
            // City (string), Street (string), BuildingNumber (int),
            // a constructor that initializes all fields, and a GetFullAddress() method that returns the
            // complete address as one string.

            //SOLUTION

            //public struct DeliveryAddress
            //{
            //    public string City;
            //    public string Street;
            //    public int BuildingNumber;
            //
            //    public DeliveryAddress(string city, string street, int buildingNumber)
            //    {
            //        City = city;
            //        Street = street;
            //        BuildingNumber = buildingNumber;
            //    }
            //
            //    public string GetFullAddress()
            //    {
            //        return $"{BuildingNumber} {Street}, {City}";
            //    }
            //}

            #endregion

            #region practical_Shipment
            // 2. Create a Shipment class with TrackingCode, Description, Weight, DeliveryFee, Destination.
            // Use private fields and public properties with these rules:
            // - TrackingCode / Description: cannot be null, empty, or whitespace
            // - Weight / DeliveryFee: must be greater than 0
            // - If an invalid value is assigned, keep the previous valid value
            // Properties:
            // - TrackingCode: read-only from outside the class
            // - Description, Weight: read/write with validation
            // - DeliveryFee: public getter and private setter
            // - Destination: public read/write
            // - EstimatedCost: calculated property = DeliveryFee + (Weight * 5), not stored in a field
            // 3. Constructor overloading:
            // - First: only trackingCode, with Description = "Unknown", Weight = 1, DeliveryFee = 50, and a default destination
            // - Second: trackingCode, description, weight, deliveryFee, destination
            // 4. Methods: UpdateDeliveryFee(decimal newFee) (only when newFee > 0) and PrintShipment()

            //SOLUTION

            //public class Shipment
            //{
            //    // Fields start with VALID defaults, so if a constructor receives an invalid value,
            //    // the property rejects it and the object still holds valid data.
            //    private string _trackingCode = "UNKNOWN";
            //    private string _description = "Unknown";
            //    private double _weight = 1;
            //    private decimal _deliveryFee = 50;
            //
            //    // Read-only from outside: public getter, private setter (only the class can change it)
            //    public string TrackingCode
            //    {
            //        get => _trackingCode;
            //        private set
            //        {
            //            if (!string.IsNullOrWhiteSpace(value))
            //            {
            //                _trackingCode = value;
            //            }
            //        }
            //    }
            //
            //    public string Description
            //    {
            //        get => _description;
            //        set
            //        {
            //            if (!string.IsNullOrWhiteSpace(value))
            //            {
            //                _description = value;
            //            }
            //        }
            //    }
            //
            //    public double Weight
            //    {
            //        get => _weight;
            //        set
            //        {
            //            if (value > 0)
            //            {
            //                _weight = value;
            //            }
            //        }
            //    }
            //
            //    // Public getter, private setter (changed from outside only through UpdateDeliveryFee)
            //    public decimal DeliveryFee
            //    {
            //        get => _deliveryFee;
            //        private set
            //        {
            //            if (value > 0)
            //            {
            //                _deliveryFee = value;
            //            }
            //        }
            //    }
            //
            //    public DeliveryAddress Destination { get; set; }
            //
            //    // Calculated when requested, no backing field
            //    public decimal EstimatedCost => DeliveryFee + ((decimal)Weight * 5);
            //
            //    // Constructor 1: only trackingCode, the rest are default values
            //    public Shipment(string trackingCode)
            //        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            //    {
            //    }
            //
            //    // Constructor 2: all values
            //    public Shipment(string trackingCode, string description, double weight,
            //                    decimal deliveryFee, DeliveryAddress destination)
            //    {
            //        TrackingCode = trackingCode;
            //        Description = description;
            //        Weight = weight;
            //        DeliveryFee = deliveryFee;
            //        Destination = destination;
            //    }
            //
            //    public void UpdateDeliveryFee(decimal newFee)
            //    {
            //        if (newFee > 0)
            //        {
            //            DeliveryFee = newFee;
            //        }
            //    }
            //
            //    public void PrintShipment()
            //    {
            //        Console.WriteLine($"Tracking Code: {TrackingCode}");
            //        Console.WriteLine($"Description: {Description}");
            //        Console.WriteLine($"Weight: {Weight} KG");
            //        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            //        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            //        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            //    }
            //}

            #endregion

            #region practical_DeliveryCenter
            // 5. Create a DeliveryCenter class:
            // - stores up to 10 shipments using a private Shipment array
            // - int indexer this[int index]: get or set a shipment by position
            //   (invalid index: getter returns null, setter does nothing)
            // - string indexer this[string trackingCode]: returns the first shipment with the matching tracking code,
            //   or null if not found
            // - bool AddShipment(Shipment shipment): adds to the first empty position and returns true,
            //   returns false when the center is full

            //SOLUTION

            //public class DeliveryCenter
            //{
            //    private Shipment[] _shipments = new Shipment[10];
            //
            //    public Shipment this[int index]
            //    {
            //        get
            //        {
            //            if (index < 0 || index >= _shipments.Length)
            //                return null;
            //            return _shipments[index];
            //        }
            //        set
            //        {
            //            if (index >= 0 && index < _shipments.Length)
            //            {
            //                _shipments[index] = value;
            //            }
            //        }
            //    }
            //
            //    public Shipment this[string trackingCode]
            //    {
            //        get
            //        {
            //            foreach (Shipment shipment in _shipments)
            //            {
            //                if (shipment != null && shipment.TrackingCode == trackingCode)
            //                {
            //                    return shipment;
            //                }
            //            }
            //            return null;
            //        }
            //    }
            //
            //    public bool AddShipment(Shipment shipment)
            //    {
            //        for (int i = 0; i < _shipments.Length; i++)
            //        {
            //            if (_shipments[i] == null)
            //            {
            //                _shipments[i] = shipment;
            //                return true;
            //            }
            //        }
            //        return false;
            //    }
            //}

            #endregion

            #region practical_Main
            // 6. In Main, build a Console Application that does the following:
            // a) Create a DeliveryCenter object.
            // b) Ask the user to enter data for three shipments.
            // c) Create each Shipment and add it to the DeliveryCenter.
            // d) Print the three shipments using the integer indexer.
            // e) Ask the user to enter a tracking code.
            // f) Search for the shipment using the string indexer.
            // g) Print the shipment when found, or print "Shipment not found."
            // h) Demonstrate the DeliveryAddress struct copy behavior.

            //SOLUTION

            //// a
            //DeliveryCenter center = new DeliveryCenter();
            //
            //// b, c
            //for (int i = 1; i <= 3; i++)
            //{
            //    Console.WriteLine($"Enter Shipment {i} Data");
            //    string trackingCode = ReadText("Tracking Code");
            //    string description = ReadText("Description");
            //    double weight = double.Parse(ReadText("Weight"));
            //    decimal deliveryFee = decimal.Parse(ReadText("Delivery Fee"));
            //    string city = ReadText("City");
            //    string street = ReadText("Street");
            //    int buildingNumber = int.Parse(ReadText("Building Number"));
            //
            //    DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            //    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);
            //
            //    if (center.AddShipment(shipment))
            //        Console.WriteLine("\nShipment added successfully.\n");
            //    else
            //        Console.WriteLine("\nDelivery center is full.\n");
            //}
            //
            //// d: print using the integer indexer
            //Console.WriteLine("--- All Shipments ---");
            //for (int i = 0; i < 3; i++)
            //{
            //    center[i]?.PrintShipment();
            //    Console.WriteLine();
            //}
            //
            //// e, f, g: search using the string indexer
            //string searchCode = ReadText("Enter a tracking code to search");
            //Shipment found = center[searchCode];
            //if (found != null)
            //    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            //else
            //    Console.WriteLine("Shipment not found.");
            //
            //// h: struct copy behavior
            //Console.WriteLine("\n--- Struct Copy Test ---");
            //DeliveryAddress original = center[0].Destination;
            //DeliveryAddress copied = original;      // struct = value type: a real copy is made
            //copied.BuildingNumber = 20;
            //copied.Street = "Makram Ebeid Street";
            //Console.WriteLine($"Original Address: {original.GetFullAddress()}");   // unchanged
            //Console.WriteLine($"Copied Address: {copied.GetFullAddress()}");
            //
            //static string ReadText(string label)
            //{
            //    Console.Write($"{label}: ");
            //    return Console.ReadLine();
            //}

            #endregion
        }
    }
}
