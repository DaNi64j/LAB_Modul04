using System;

namespace Lab_Modul04
{
    public class Bicycle : ITransport
    {
        public string Model { get; set; }  // Модель
        public int Speed { get; set; }     // Скорость

        public Bicycle(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Велосипед {Model} едет по велодорожке со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Велосипед {Model} не требует заправки");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- ВЕЛОСИПЕД ---");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Скорость: {Speed} км/ч");
        }
    }
}