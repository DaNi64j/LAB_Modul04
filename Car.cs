using System;

namespace Lab_Modul04
{
    public class Car : ITransport
    {
        public string Model { get; set; }  // Модель
        public int Speed { get; set; }     // Скорость

        public Car(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Автомобиль {Model} едет по дороге со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка автомобиля {Model} бензином");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- АВТОМОБИЛЬ ---");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Скорость: {Speed} км/ч");
        }
    }
}