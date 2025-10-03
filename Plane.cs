using System;

namespace Lab_Modul04
{
    public class Plane : ITransport
    {
        public string Model { get; set; }  // Модель
        public int Speed { get; set; }     // Скорость

        public Plane(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Самолет {Model} летит на высоте 10000 м со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка самолета {Model} авиационным топливом");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- САМОЛЕТ ---");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Скорость: {Speed} км/ч");
        }
    }
}