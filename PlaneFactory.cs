using System;

namespace Lab_Modul04
{
    public class PlaneFactory : TransportFactory
    {
        private string model;
        private int speed;

        public PlaneFactory(string model, int speed)
        {
            this.model = model;
            this.speed = speed;
        }

        public override ITransport CreateTransport()
        {
            return new Plane(model, speed);
        }
    }
}