using System;

namespace C50_GSat_OOP02
{
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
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
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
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

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m); }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "TRK-DEFAULT";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50m;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "TRK-DEFAULT";
            _description = !string.IsNullOrWhiteSpace(description) ? description : "Unknown";
            _weight = weight > 0 ? weight : 1;
            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }

        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee >= 0 ? extraFee : 0m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5m) + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = !string.IsNullOrWhiteSpace(destinationCountry) ? destinationCountry : "Unknown";
            CustomsFee = customsFee >= 0 ? customsFee : 0m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code      : {TrackingCode}");
            Console.WriteLine($"Description        : {Description}");
            Console.WriteLine($"Weight             : {Weight} KG");
            Console.WriteLine($"Delivery Fee       : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee        : {CustomsFee} EGP");
            Console.WriteLine($"Destination        : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost     : {EstimatedCost} EGP");
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;
        private string _centerName;

        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _centerName = value;
                }
            }
        }

        public DeliveryCenter(string centerName = "Default Center")
        {
            CenterName = !string.IsNullOrWhiteSpace(centerName) ? centerName : "Default Center";
            _shipments = new Shipment[20];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                {
                    return _shipments[index];
                }
                return null;
            }
            set
            {
                if (index >= 0 && index < _count && value != null)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                        {
                            return _shipments[i];
                        }
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
            {
                return false;
            }

            _shipments[_count] = shipment;
            _count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }
                    _shipments[_count - 1] = null;
                    _count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine($"Delivery Center : {CenterName}");
            Console.WriteLine("==========================================");

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();
                Console.WriteLine("------------------------------------------");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? string.Empty;
            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("\n--- Enter Standard Shipment Data ---");
            Shipment standard = ReadStandardShipment();

            Console.WriteLine("\n--- Enter Express Shipment Data ---");
            Shipment express = ReadExpressShipment();

            Console.WriteLine("\n--- Enter International Shipment Data ---");
            Shipment international = ReadInternationalShipment();

            if (center.AddShipment(standard)) Console.WriteLine("Shipment added successfully.");
            if (center.AddShipment(express)) Console.WriteLine("Shipment added successfully.");
            if (center.AddShipment(international)) Console.WriteLine("Shipment added successfully.");

            Console.WriteLine();
            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;
            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine($"Shipment Found: {found.TrackingCode} - {found.Description} (Estimated Cost: {found.EstimatedCost} EGP)");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? string.Empty;

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found to remove.");
            }

            Console.WriteLine("\n--- Remaining Shipments ---");
            center.PrintAllShipments();
        }

        private static (string code, string desc, double weight, decimal fee, DeliveryAddress address) ReadBaseData()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine() ?? string.Empty;

            Console.Write("Description: ");
            string desc = Console.ReadLine() ?? string.Empty;

            Console.Write("Weight: ");
            double.TryParse(Console.ReadLine(), out double weight);

            Console.Write("Delivery Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal fee);

            Console.Write("City: ");
            string city = Console.ReadLine() ?? string.Empty;

            Console.Write("Street: ");
            string street = Console.ReadLine() ?? string.Empty;

            Console.Write("Building Number: ");
            int.TryParse(Console.ReadLine(), out int buildingNumber);

            return (code, desc, weight, fee, new DeliveryAddress(city, street, buildingNumber));
        }

        private static StandardShipment ReadStandardShipment()
        {
            var baseData = ReadBaseData();
            return new StandardShipment(baseData.code, baseData.desc, baseData.weight, baseData.fee, baseData.address);
        }

        private static ExpressShipment ReadExpressShipment()
        {
            var baseData = ReadBaseData();
            Console.Write("Extra Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal extraFee);
            return new ExpressShipment(baseData.code, baseData.desc, baseData.weight, baseData.fee, baseData.address, extraFee);
        }

        private static InternationalShipment ReadInternationalShipment()
        {
            var baseData = ReadBaseData();
            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? string.Empty;

            Console.Write("Customs Fee: ");
            decimal.TryParse(Console.ReadLine(), out decimal customsFee);

            return new InternationalShipment(baseData.code, baseData.desc, baseData.weight, baseData.fee, baseData.address, country, customsFee);
        }
    }
}