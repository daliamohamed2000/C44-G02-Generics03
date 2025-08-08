namespace AdvancedCS3
{
    internal class Car : IEquatable<Car>
    {
        public int Code { get; set; }
        public string? Model { get; set; }
        public decimal Speed { get; set; }
        public Car(int code, string? model, decimal speed)        {
            Code = code;
            Model = model;
            Speed = speed;
        }
        public override string ToString()
        {
            return $"{Code}::{Model}::{Speed}";
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Model, Speed);
        }

        public bool Equals(Car? other)
        {
            if (other is null) return false;
            return Code == other.Code && Model == other.Model && Speed == other.Speed;
        }
    }
}
