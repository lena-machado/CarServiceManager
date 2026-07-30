using Microsoft.VisualBasic.FileIO;

class Program
{
    static void Main(string[] args)
    {

        // This is a box that stores all customers, vehicles and services.
        GarageManager garageManager = new GarageManager();

        Customer c1 = new Customer(0, "John Doe","john@gmail.com","922999999");
        Customer c2 = new Customer(0, "Marie Doe", "marie@gmail.com", "922888888");
        garageManager.AddCustomer(c1);
        garageManager.AddCustomer(c2);

        Vehicle v1 = new Vehicle(0, c1.Id, "ABC1234", "Toyota", "Corolla", 2020);
        Vehicle v2 = new Vehicle(0, c2.Id, "XYZ5678", "Honda", "Civic", 2019);
        garageManager.AddVehicle(v1);
        garageManager.AddVehicle(v2);
       
        InicialMenu();

        // Display the menu options to the user
        void InicialMenu()
        {
            Console.WriteLine("Welcome to the Car Service Manager!");
            Console.WriteLine("1. Add Customer");
            Console.WriteLine("2. Add Vehicle");
            Console.WriteLine("3. Add Service");
            Console.WriteLine("4. List Customers");
            Console.WriteLine("5. List Vehicles");
            Console.WriteLine("6. List Services");
            Console.WriteLine("7. Exit");
            Console.Write("Please select an option: ");

            string? option = Console.ReadLine();

            if (!int.TryParse(option, out int value))
            {
                Console.WriteLine("Invalid option. Please try again."); Console.WriteLine(value);
                InicialMenu();
                return;
            }

            switch (value)
            {
                case 1:
                    AddCustomer();
                    break;
                case 2:
                    AddVehicle();
                    break;
                case 3:
                    AddService();
                    break;
                case 4:
                    ListCustomers();
                    break;
                case 5:
                    ListVehicles();
                    break;
                case 6:
                    ListServices();
                    break;
                case 7:
                    Console.WriteLine("Exiting the program. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    InicialMenu();
                    break;
            }
        }
        // Methods for each menu option
        void AddCustomer()
        {
            Console.WriteLine("Customer Name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Customer Email: ");
            string email = Console.ReadLine();

            Console.WriteLine("Customer Phone Number: ");
            string phoneNumber = Console.ReadLine();

            Customer customer = new Customer(0, name, email, phoneNumber);
            garageManager.AddCustomer(customer);

            Console.WriteLine($"Customer {customer.Name} added successfully!"); 

            PressAnyKey();
            InicialMenu();
        }

        void AddVehicle()
        {
            Console.WriteLine("Brand: ");
            string brand = Console.ReadLine();

            Console.WriteLine("Model: ");
            string model = Console.ReadLine();

            Console.WriteLine("Year: ");
            string yearInput = Console.ReadLine();

            if (!int.TryParse(yearInput, out int year))
            {
                Console.WriteLine("Invalid year.");
                PressAnyKey();
                InicialMenu();
                return;
            }

            try
            {
                if (year < 1900 || year > DateTime.Now.Year)
                {
                    throw new InvalidVehicleYearException("The vehicle year is invalid.");
                }
            }
            catch (InvalidVehicleYearException ex)
            {
                Console.WriteLine(ex.Message);
                PressAnyKey();
                InicialMenu();
                return;
            }

            Console.WriteLine("License Plate: ");
            string licensePlate = Console.ReadLine();

            Console.WriteLine("Customer ID: ");
            string customerIdInput = Console.ReadLine();
            int customerId = int.TryParse(customerIdInput, out int parsedCustomerId) ? parsedCustomerId : 0;

            Vehicle vehicle = new Vehicle(0, customerId, licensePlate, brand, model, year);
            garageManager.AddVehicle(vehicle);

            Console.WriteLine($"Vehicle {vehicle.LicensePlate} added successfully!");

            PressAnyKey();
            InicialMenu();
        }

        void AddService()
        {
            Console.Write("Vehicle ID: ");
            int vehicleId;
            if (!int.TryParse(Console.ReadLine(), out vehicleId))
            {
                Console.WriteLine("Invalid vehicle ID.");
                PressAnyKey();
                InicialMenu();
                return;
            }

            Vehicle? vehicle = garageManager.GetVehicles().FirstOrDefault(v => v.Id == vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                PressAnyKey();
                InicialMenu();
                return;
            }

            Console.WriteLine("Select a Service:");
            Console.WriteLine("1. Oil Change");
            Console.WriteLine("2. Brake Service");
            Console.WriteLine("3. Vehicle Inspection");

            string option = Console.ReadLine();

            Service service;

            switch (option)
            {
                case "1":

                    Console.Write("Oil Type: ");
                    string oilType = Console.ReadLine();

                    Console.Write("Service Price: ");
                    decimal oilPrice = decimal.TryParse(Console.ReadLine(), out decimal parsedOilPrice) ? parsedOilPrice : 0;

                    service = new OilChange(vehicleId, oilPrice, oilType);
                    break;

                case "2":

                    Console.Write("Brake pads changed? (true/false): ");
                    bool brakePadsChanged = bool.TryParse(Console.ReadLine(), out bool parsedBrakePadsChanged) ? parsedBrakePadsChanged : false;

                    Console.Write("Service Price: ");
                    decimal brakePrice = decimal.TryParse(Console.ReadLine(), out decimal parsedBrakePrice) ? parsedBrakePrice : 0;

                    service = new BrakeService(vehicleId, brakePrice, brakePadsChanged);
                    break;

                case "3":

                    Console.Write("Inspection approved? (true/false): ");
                    bool approved = bool.TryParse(Console.ReadLine(), out bool parsedApproved) ? parsedApproved : false;

                    Console.Write("Service Price: ");
                    decimal inspectionPrice = decimal.TryParse(Console.ReadLine(), out decimal parsedInspectionPrice) ? parsedInspectionPrice : 0;

                    service = new VehicleInspection(vehicleId, inspectionPrice, approved);
                    break;

                default:
                    Console.WriteLine("Invalid option.");
                    PressAnyKey();
                    InicialMenu();
                    return;
            }

            garageManager.AddService(service);

            Console.WriteLine($"Service '{service.Description}' added to vehicle {vehicle.LicensePlate} successfully!");

            PressAnyKey();
            InicialMenu();
        }

        void ListCustomers( )
        {
            Console.WriteLine("\n--- CUSTOMER LIST ---");
                Console.WriteLine();
            foreach (Customer customer in garageManager.GetCustomers())
            {
                Console.WriteLine($" - {customer.Name}");
                Console.WriteLine($" - {customer.Email}");
                Console.WriteLine($" - {customer.PhoneNumber}");
                Console.WriteLine("--------------------");
            }
            PressAnyKey();
            InicialMenu();
        }

        void ListVehicles( )
        {
            Console.WriteLine("\n--- VEHICLE LIST ---");
                Console.WriteLine();
            foreach (Vehicle vehicle in garageManager.GetVehicles())
            {
                // Relation is between vehicle and customer - One to many
                Customer? owner = garageManager.GetCustomers().FirstOrDefault(c => c.Id == vehicle.CustomerId);

                Console.WriteLine($"Plate: {vehicle.LicensePlate}");
                Console.WriteLine($"Brand: {vehicle.Brand}");
                Console.WriteLine($"Model: {vehicle.Model}");
                Console.WriteLine($"Year: {vehicle.Year}");
                Console.WriteLine($"Owner: {owner?.Name}");
                Console.WriteLine("--------------------");
            }
            PressAnyKey();
            InicialMenu();
        }

        void ListServices( )
        {
            Console.WriteLine("\n--- SERVICE LIST ---");
            Console.WriteLine();
            foreach (Service service in garageManager.GetServices())
            {
                // Relation is between service and vehicle
                Vehicle? vehicle = garageManager.GetVehicles().FirstOrDefault(v => v.Id == service.VehicleId);

                Console.WriteLine($"Service: {vehicle?.LicensePlate}");
                // Poliformism - Each service has its own description
                service.DisplayServiceDetails();
                Console.WriteLine("--------------------");
            }
            PressAnyKey();
            InicialMenu();
        }

        void PressAnyKey()
        {
            Console.WriteLine("Clique para avançar");
            Console.ReadLine();
        }
    }

    interface IChargeable
    {
        decimal CalculateCost();
    }
    // Classes 
    class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public Customer(int id, string name, string email, string phoneNumber)
        {
            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }
    }

    class Vehicle
    {
        public int Id { get; set; }
        public int CustomerId { get; set; } = 0;
        public string LicensePlate { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; } = 0;
        public Vehicle(int id, int customerId, string licensePlate, string brand, string model, int year)
        {
            Id = id;
            CustomerId = customerId;
            LicensePlate = licensePlate;
            Brand = brand;
            Model = model;
            Year = year;
        }
    }

    class Service
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public Service(int id, int vehicleId, string description, decimal price)
        {
            Id = id;
            VehicleId = vehicleId;
            Description = description;
            Price = price;
        }

        // Method
        public virtual void DisplayServiceDetails()
        {
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Price: {Price:F2}");
        }

    }

    // Herança - Inheritance
    class OilChange : Service, IChargeable
    {
       public string OilType { get; set; }
        public OilChange(int vehicleId, decimal price, string oilType)
            : base(0, vehicleId, "Oil Change", price)
        {
            OilType = oilType;
        }

        public override void DisplayServiceDetails()
        {
            base.DisplayServiceDetails();
            Console.WriteLine($"Oil Type: {OilType}");
        }
        public decimal CalculateCost()
        {
            return Price;
        }

    }
    class BrakeService : Service, IChargeable
    {
        public bool BrakePadsChanged { get; set; }

        public BrakeService(int vehicleId, decimal price, bool brakePadsChanged)
            : base(0, vehicleId, "Brake Service", price)
        {
            BrakePadsChanged = brakePadsChanged;
        }
        public override void DisplayServiceDetails()
        {
            base.DisplayServiceDetails();
            Console.WriteLine($"Brake Pads Changed: {BrakePadsChanged}");
        }
        public decimal CalculateCost()
        {
            return Price;
        }

    }

    class VehicleInspection : Service, IChargeable
    {
        public bool Approved { get; set; }

        public VehicleInspection(int vehicleId, decimal price, bool approved)
            : base(0, vehicleId, "Vehicle Inspection", price)
        {
            Approved = approved;
        }
        public override void DisplayServiceDetails()
        {
            base.DisplayServiceDetails();
            Console.WriteLine($"Approved: {Approved}");
        }
        public decimal CalculateCost()
        {
            return Price;
        }

    }

    class Repository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public List<T> GetAll()
        {
            return items;
        }

        public bool Remove(T item)
        {
            return items.Remove(item);
        }
    }

    class GarageManager
    {
        private int nextCustomerId = 1;
        private int nextVehicleId = 1;
        private int nextServiceId = 1;

        private Repository<Customer> customers = new Repository<Customer>();
        private Repository<Vehicle> vehicles = new Repository<Vehicle>();
        private Repository<Service> services = new Repository<Service>();
        public void AddCustomer(Customer customer)
        {
            customer.Id = nextCustomerId++;
            customers.Add(customer);
        }
        public void AddVehicle(Vehicle vehicle)
        {
            vehicle.Id = nextVehicleId++;
            vehicles.Add(vehicle);
        }
        public void AddService(Service service)
        {
            service.Id = nextServiceId++;
            services.Add(service);
        }
        public List<Customer> GetCustomers()
        {
            return customers.GetAll();
        }
        public List<Vehicle> GetVehicles()
        {
            return vehicles.GetAll();
        }
        public List<Service> GetServices()
        {
            return services.GetAll();
        }
    }
    class InvalidVehicleYearException : Exception
    {
        public InvalidVehicleYearException(string message)
            : base(message)
        {
        }
    }
}