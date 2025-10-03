using System;

namespace Lab_Modul04
{
    public abstract class TransportFactory
    {
        // Фабричный метод
        public abstract ITransport CreateTransport();

        // Метод для тестирования транспорта
        public void TestTransport()
        {
            ITransport transport = CreateTransport();
            transport.DisplayInfo();
            transport.Move();
            transport.FuelUp();
        }
    }
}