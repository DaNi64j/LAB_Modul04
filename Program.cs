using System;
using System.Collections.Generic;

namespace Lab_Modul04
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<ITransport> transports = new List<ITransport>();

            while (true)
            {
                Console.WriteLine("\nСИСТЕМА УПРАВЛЕНИЯ ТРАНСПОРТОМ");
                Console.WriteLine("\nВыберите тип транспорта:");
                Console.WriteLine("1. Автомобиль");
                Console.WriteLine("2. Мотоцикл");
                Console.WriteLine("3. Самолет");
                Console.WriteLine("4. Велосипед");
                Console.WriteLine("5. Показать все транспортные средства");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();
                if (choice == "0") break;

                TransportFactory factory = null;

                switch (choice)
                {
                    case "1":
                        Console.Write("Введите модель автомобиля: ");
                        string carModel = Console.ReadLine();
                        Console.Write("Введите скорость (км/ч): ");
                        int carSpeed = int.Parse(Console.ReadLine());
                        factory = new CarFactory(carModel, carSpeed);
                        break;

                    case "2":
                        Console.Write("Введите модель мотоцикла: ");
                        string motoModel = Console.ReadLine();
                        Console.Write("Введите скорость (км/ч): ");
                        int motoSpeed = int.Parse(Console.ReadLine());
                        factory = new MotorcycleFactory(motoModel, motoSpeed);
                        break;

                    case "3":
                        Console.Write("Введите модель самолета: ");
                        string planeModel = Console.ReadLine();
                        Console.Write("Введите скорость (км/ч): ");
                        int planeSpeed = int.Parse(Console.ReadLine());
                        factory = new PlaneFactory(planeModel, planeSpeed);
                        break;

                    case "4":
                        Console.Write("Введите модель велосипеда: ");
                        string bikeModel = Console.ReadLine();
                        Console.Write("Введите скорость (км/ч): ");
                        int bikeSpeed = int.Parse(Console.ReadLine());
                        factory = new BicycleFactory(bikeModel, bikeSpeed);
                        break;

                    case "5":
                        Console.WriteLine("\nСПИСОК ВСЕХ ТРАНСПОРТНЫХ СРЕДСТВ:");
                        if (transports.Count == 0)
                        {
                            Console.WriteLine("Транспортные средства не созданы");
                        }
                        else
                        {
                            for (int i = 0; i < transports.Count; i++)
                            {
                                Console.WriteLine($"\n--- Транспорт #{i + 1} ---");
                                transports[i].DisplayInfo();
                            }
                        }
                        Console.WriteLine("\nНажмите Enter для продолжения...");
                        Console.ReadLine();
                        continue;

                    default:
                        Console.WriteLine("Неверный выбор");
                        continue;
                }

                if (factory != null)
                {
                    ITransport transport = factory.CreateTransport();
                    transports.Add(transport);

                    Console.WriteLine("\nТранспортное средство создано");
                    factory.TestTransport();

                    Console.WriteLine("\nНажмите Enter для продолжения...");
                    Console.ReadLine();
                }
            }

            Console.WriteLine("\nСпасибо за использование системы");
        }
    }
}