using System;

public class Journal
{
  
    public string Name { get; set; }
    public int Year { get; set; }
    public string Description { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    private int employees;
    public int Employees
    {
        get => employees;
        set => employees = value < 0 ? 0 : value; 
    }

   
    public Journal(string name, int year, string description, string phone, string email, int employees = 0)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name required", nameof(name));
        if (string.IsNullOrWhiteSpace(description)) throw new ArgumentException("Description required", nameof(description));
        if (string.IsNullOrWhiteSpace(phone)) throw new ArgumentException("Phone required", nameof(phone));
        if (string.IsNullOrWhiteSpace(email)) throw new ArgumentException("Email required", nameof(email));

        Name = name;
        Year = year;
        Description = description;
        Phone = phone;
        Email = email;
        Employees = employees;
    }

  
    public static Journal operator +(Journal j, int value)
    {
        if (j is null) throw new ArgumentNullException(nameof(j));
        return new Journal(j.Name, j.Year, j.Description, j.Phone, j.Email, j.Employees + value);
    }

    public static Journal operator -(Journal j, int value)
    {
        if (j is null) throw new ArgumentNullException(nameof(j));
        return new Journal(j.Name, j.Year, j.Description, j.Phone, j.Email, j.Employees - value);
    }

 
    public static bool operator ==(Journal a, Journal b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.Employees == b.Employees;
    }

    public static bool operator !=(Journal a, Journal b) => !(a == b);

    public static bool operator >(Journal a, Journal b)
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        if (b is null) throw new ArgumentNullException(nameof(b));
        return a.Employees > b.Employees;
    }

    public static bool operator <(Journal a, Journal b)
    {
        if (a is null) throw new ArgumentNullException(nameof(a));
        if (b is null) throw new ArgumentNullException(nameof(b));
        return a.Employees < b.Employees;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Journal j) return this.Employees == j.Employees;
        return false;
    }

    public override int GetHashCode() => Employees.GetHashCode();

    public override string ToString()
        => $"{Name} ({Year}) — employees: {Employees}";
}

internal class Program
{
    private static void Main()
    {
       
        var j1 = new Journal("Tech Monthly", 2001, "IT magazine", "+380123456789", "info@tech.com", 12);
        var j2 = new Journal("Science Weekly", 1998, "Science mag", "+380987654321", "contact@science.com", 8);

        Console.WriteLine(j1); 
        Console.WriteLine(j2); 

        var j3 = j1 + 3; 
        Console.WriteLine($"After hiring: {j3}");

        var j4 = j3 - 5;
        Console.WriteLine($"After layoffs: {j4}");

        Console.WriteLine($"j1 == j2 ? {(j1 == j2)}");
        Console.WriteLine($"j1 > j2 ? {(j1 > j2)}");
        Console.WriteLine($"j4 < j2 ? {(j4 < j2)}");

        
    }
}

//-------task2----
public class Store
{
    public string Name { get; set; }
    public string Address { get; set; }
    public string Profile { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }

    private double area;
    public double Area
    {
        get => area;
        set => area = value < 0 ? 0 : value;
    }

    public static Store operator +(Store s, double value)
    {
        s.Area += value;
        return s;
    }

    public static Store operator -(Store s, double value)
    {
        s.Area -= value;
        return s;
    }

    public static bool operator ==(Store a, Store b)
        => a.Area == b.Area;

    public static bool operator !=(Store a, Store b)
        => !(a == b);

    public static bool operator >(Store a, Store b)
        => a.Area > b.Area;

    public static bool operator <(Store a, Store b)
        => a.Area < b.Area;

    public override bool Equals(object obj)
    {
        if (obj is Store s)
            return s.Area == Area;
        return false;
    }

    public override int GetHashCode()
        => Area.GetHashCode();
}