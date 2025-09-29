namespace FuelforCarsSepOvning
{
    class Program
    {
        static void Main(string[] args)
        {
            Vehicle.Car myCar = new Vehicle.Car("Saab", 0.9); //nytt objekt
            
            Vehicle myMotorcycle = new Vehicle.Motorcycle("Duke", 0.4);

            myCar.CalculateEfficiency();
            myMotorcycle.CalculateEfficiency();
        }
    }

    public class Vehicle
    {
        public string Name { get; set; }
        public double FuelConsumption { get; set; } //liter per mil

        public Vehicle(String name, double fuelConsumption) //double = DECIMALTAL
        {
            Name = name;
            FuelConsumption = fuelConsumption;
        }

        public virtual void CalculateEfficiency() //vitruel metod 
        {
            double distance = 10 / FuelConsumption;
            Console.WriteLine($"{Name} kommer {distance:F2} mil på 10 liter bränsle. ");
        }

        public class Car : Vehicle //subklass som ärver från basklass
        {
            public Car(string name, double fuelConsumption) : base(name, fuelConsumption) { } //Car har egenskaper som namn och FuelConsumption som kommer även finnas på motorcycle //BASE(NAME,FUELCONSUMPTION ANVÄNDS FÖR ATT SKICKA VIDARE ARGUMENTET TILL BASKLASSEN KONSTRUKTÖR

            public override void CalculateEfficiency()
            {
                double distance = 10 / FuelConsumption;
                Console.WriteLine($"Bilen {Name} kör {distance:F2} mil på 10 liter bränsle. ");
            }




            
            
        }

        public class Motorcycle : Vehicle //subklass ärver från basklass
        {
            public Motorcycle(string name, double fuelConsumption) : base(name,fuelConsumption) { } //när du skapar ett objekt så kommer den behöva NAMN och BRÄNSLEFÖRBRUKTNING

            public override void CalculateEfficiency()
            {
                double distance = 10 / FuelConsumption; //BERÄKNAR hur långt du kommer på 10 liter bränsle så t.ex om det är 0.5 liter milen 10 / 0.5 = 20 mil 
                Console.WriteLine($"motorcyclen {Name} kör {distance:F2} mil på 10 liter bränsle. "); //distance:F2 betyder att talet kommer att visas med två decimaler
            }
        }
    }
}
