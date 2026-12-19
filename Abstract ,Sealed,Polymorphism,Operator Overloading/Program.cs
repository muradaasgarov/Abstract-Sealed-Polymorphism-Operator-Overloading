namespace Abstract__Sealed_Polymorphism_Operator_Overloading
{
    internal class Program
    {
        class Vehicle
        {
            public string Brand { get; set; }
            public string Model { get; set; }
            public int Year { get; set; }
            public int MileAgeKm { get; private set; }
            public bool IsRunning { get; private set; }


            public Vehicle(string brand, string model, int year)
            {
                Brand = brand;
                Model = model;

                if (year < 1886)
                {
                    Console.WriteLine("Year 1886-dan kicik ola bilmez! Year 1886 olaraq teyin edildi.");
                    Year = 1886;
                }
                else
                {
                    Year = year;
                }
                MileAgeKm = 0;
                IsRunning = false;

            }

            public void Start()
            {
                IsRunning = true;
                Console.WriteLine($"{Brand} {Model} muherriki ise salindi.");
            }

            public void Stop()
            {
                IsRunning = false;
                Console.WriteLine($"{Brand} {Model} muherriki sonduruldu.");
            }
            public void Drive(int km)
            {
                if (km <= 0)
                {
                    Console.WriteLine("Km 0-dan boyuk olmalidir!");
                    return;
                }
                if (!IsRunning)
                {
                    Console.WriteLine($"Evvelce muherriki ise salin!");
                    return;
                }
                MileAgeKm += km;
                Console.WriteLine($"{km} km suruldu.Umumi: {MileAgeKm} km");
            }
            public virtual void ShowInfo()
            {
                Console.WriteLine($"Type: {GetType().Name}");
                Console.WriteLine($"Brand: {Brand}");
                Console.WriteLine($"Model: {Model}");
                Console.WriteLine($"Year: {Year}");
                Console.WriteLine($"MileAgeKm: {MileAgeKm}");
                Console.WriteLine($"Running: {(IsRunning ? "Yes" : "No")}");
            }



                static void Main(string[] args)
            {
                Vehicle car = new Vehicle("Toyota", "Camry", 2020);

                car.Drive(50); 
                car.Start();
                car.Drive(150);
                car.Drive(125000);
                car.ShowInfo();

            }
        }
    }
}
