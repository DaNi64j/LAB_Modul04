using System;

namespace Lab_Modul04
{
    public class Motorcycle : ITransport
    {
        public string Model { get; set; }  // Модель
        public int Speed { get; set; }     // Скорость

        public Motorcycle(string model, int speed)
        {
            Model = model;
            Speed = speed;
        }

        public void Move()
        {
            Console.WriteLine($"Мотоцикл {Model} мчится по трассе со скоростью {Speed} км/ч");
        }

        public void FuelUp()
        {
            Console.WriteLine($"Заправка мотоцикла {Model} бензином");
        }

        public void DisplayInfo()
        {
            Console.WriteLine("\n--- МОТОЦИКЛ ---");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Скорость: {Speed} км/ч");
        }
    }
}