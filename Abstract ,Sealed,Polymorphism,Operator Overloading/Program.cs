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
    }


        static void Main(string[] args)
        {
            
        }
    }
}
