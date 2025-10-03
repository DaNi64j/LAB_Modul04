using System;

namespace Lab_Modul04
{
    public class CarFactory : TransportFactory
    {
        private string model;
        private int speed;

        public CarFactory(string model, int speed)
        {
            this.model = model;
            this.speed = speed;
        }

        public override ITransport CreateTransport()
        {
            return new Car(model, speed);
        }
    }
}