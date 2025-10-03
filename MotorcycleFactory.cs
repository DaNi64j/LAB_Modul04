using System;

namespace Lab_Modul04
{
    public class MotorcycleFactory : TransportFactory
    {
        private string model;
        private int speed;

        public MotorcycleFactory(string model, int speed)
        {
            this.model = model;
            this.speed = speed;
        }

        public override ITransport CreateTransport()
        {
            return new Motorcycle(model, speed);
        }
    }
}