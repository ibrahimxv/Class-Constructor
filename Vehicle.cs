using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;



namespace ConsoleApp40
{

     class Vehicle
    {
        public string Color {  get; set; }
        public int Year { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public double FuelCapacity { get; set; }
        public double FuelFor1Km { get; set; }
        public double CurrentFuel  { get; set; }

        public Vehicle(
         string color,
         int year,
         string brand,
         string model,
         double fuelcapacity,
         double fuelfor1km,
         double currentfuel)
        {
            Color = color;
            Year = year;
            Brand = brand;
            Model = model;
            FuelCapacity = fuelcapacity;
            FuelFor1Km = fuelfor1km;
            CurrentFuel = currentfuel;
        }
         public void ShowInfo()
        {
            Console.WriteLine($"Color: {Color}");
            Console.WriteLine($"Year: {Year}");
            Console.WriteLine($"Brand: {Brand}");
            Console.WriteLine($"Model: {Model}");
            Console.WriteLine($"Fuel Capacity: {FuelCapacity}");
            Console.WriteLine($"Fuel For 1Km: {FuelFor1Km}");
            Console.WriteLine($"Current Fuel: {CurrentFuel}");
        }
        
        public void Drive(double km)
        {
            double fuel = km * FuelFor1Km;

            if (fuel < CurrentFuel)
            {
                CurrentFuel = CurrentFuel - fuel;

                Console.WriteLine("Masin getdi");
                Console.WriteLine($"Qalan benzin: {CurrentFuel}");
            }
            else
            {
                Console.WriteLine("Benzin kifayet etmir");
            }
        }
    }
}
