using System;

namespace ShopTask
{
   
    public class Shop
    {
        private string name;
        private string address;
        private double area;

        public string Name
        {
            get => name;
            set => name = value ?? throw new ArgumentNullException(nameof(Name));
        }

        public string Address
        {
            get => address;
            set => address = value ?? throw new ArgumentNullException(nameof(Address));
        }

        public double Area
        {
            get => area;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Площа не може бути від'ємною.", nameof(Area));
                area = value;
            }
        }

        public Shop(string name, string address, double area)
        {
            Name = name;
            Address = address;
            Area = area;
        }

        public static Shop operator +(Shop shop, double increment)
        {
            if (increment < 0)
                throw new ArgumentException("Приріст площі не може бути від'ємним.");
            return new Shop(shop.Name, shop.Address, shop.Area + increment);
        }

        public static Shop operator -(Shop shop, double decrement)
        {
            if (decrement < 0)
                throw new ArgumentException("Зменшення площі не може бути від'ємним.");
            double newArea = shop.Area - decrement;
            if (newArea < 0)
                throw new InvalidOperationException("Площа не може стати від'ємною.");
            return new Shop(shop.Name, shop.Address, newArea);
        }

        public static bool operator ==(Shop a, Shop b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return Math.Abs(a.Area - b.Area) < 1e-9; 
        }

        public static bool operator !=(Shop a, Shop b) => !(a == b);

        public static bool operator <(Shop a, Shop b)
        {
            if (a is null || b is null)
                throw new ArgumentNullException();
            return a.Area < b.Area;
        }

        public static bool operator >(Shop a, Shop b)
        {
            if (a is null || b is null)
                throw new ArgumentNullException();
            return a.Area > b.Area;
        }

        public override bool Equals(object obj)
        {
            if (obj is Shop other)
                return this == other;
            return false;
        }

        public override int GetHashCode()
        {
            return Name?.GetHashCode() ?? 0 ^ Address?.GetHashCode() ?? 0 ^ Area.GetHashCode();
        }

        public override string ToString()
        {
            return $"Магазин \"{Name}\", адреса: {Address}, площа: {Area:F2} кв.м.";
        }
    }
}