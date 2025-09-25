using System;

namespace CityTravel
{
    public abstract class CityBase
    {
        public string Name { get; protected set; }
        public int Population { get; protected set; }
        public bool Charger { get; protected set; }
        public int X { get; protected set; }
        public int Y { get; protected set; }

        public CityBase(string name, int population, bool charger, int x, int y)
        {
            Name = name;
            Population = population;
            Charger = charger;
            X = x;
            Y = y;
        }

        public double DistanceTo(CityBase other)
        {
            double dx = other.X;
            double dy = other.Y;

            return dx * dx + dy * dy;
        }
    }
}
