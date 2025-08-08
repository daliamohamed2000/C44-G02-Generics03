namespace AdvancedCS3
{
    internal class Employee : IComparable<Employee>
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Salary { get; set; }
        public Employee(int id, string name, double salary)
        {
            Id = id;
            Name = name;
            Salary = salary;
        }
        public override string ToString()
        {
            return $"id: {Id}, name: {Name}, salary: {Salary}";
        }
        public override bool Equals(object? obj)
        {
            Employee? employee = obj as Employee;
            if (employee is null) return false;
            return Id == employee.Id && Name == employee.Name && Salary == employee.Salary;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        public int CompareTo(Employee? other)
        {
            if (other is null) return 1;
            return Id.CompareTo(other.Id);
        }
    }
}
