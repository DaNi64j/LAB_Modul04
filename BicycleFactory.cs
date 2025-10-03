using System;

namespace Lab_Modul04
{
    public class BicycleFactory : TransportFactory
    {
        private string model;
        private int speed;

        public BicycleFactory(string model, int speed)
        {
            this.model = model;
            this.speed = speed;
        }

        public override ITransport CreateTransport()
        {
            return new Bicycle(model, speed);
        }
    }
}