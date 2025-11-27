using System;

public class Car
{
    private int speed;

    public int Speed
    {
        get { return speed; }
        set
        {
            if (value < 0 || value > 300)
            {
                Console.WriteLine("Скорость не может превышать 300!");
                return;
            }
            speed = value;
        }
    }

    public string Model { get; set; } = "Unknown";

    public Car(string model, int speed)
    {
        Model = model;
        Speed = speed;
    }

    public void Drive()
    {
        Console.WriteLine($"{Model} едет со скоростью {Speed} км/ч.");
    }
}

public class Phone
{
    private int battery;

    public int BatteryLevel
    {
        get { return battery; }
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Заряд не может превышать 100!");
                return;
            }
            battery = value;
        }
    }

    public string Brand { get; init; }

    public Phone(string brand, int initialCharge)
    {
        Brand = brand;
        BatteryLevel = initialCharge;
    }

    public void Use()
    {
        BatteryLevel -= 10;
        if (BatteryLevel < 0) BatteryLevel = 0;
        Console.WriteLine($"{Brand}: заряд {BatteryLevel}%.");
    }
}

public class Book
{
    private string title;

    public string Title
    {
        get { return title; }
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Console.WriteLine("Название не может быть пустым!");
                return;
            }
            title = value;
        }
    }

    public int Pages { get; set; } = 1;

    public bool IsLong => Pages > 300;

    public Book(string title)
    {
        Title = title;
    }

    public void Info()
    {
        Console.WriteLine($"Книга: {Title}, страниц: {Pages}, длинная: {(IsLong ? "да" : "нет")}");
    }
}

public class Player
{
    private int level;
    private int health;

    public int Level
    {
        get { return level; }
        set
        {
            if (value < 1 || value > 100)
            {
                Console.WriteLine("Уровень должен быть от 1 до 100!");
                return;
            }
            level = value;
        }
    }

    public int Health
    {
        get { return health; }
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Здоровье должно быть от 0 до 100!");
                return;
            }
            health = value;
        }
    }

    public string Name { get; init; }

    public bool IsAlive => Health > 0;

    public Player(string name, int level, int health)
    {
        Name = name;
        Level = level;
        Health = health;
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0) Health = 0;

        Console.WriteLine($"Игрок: {Name}, уровень: {Level}, здоровье: {Health}, жив: {(IsAlive ? "да" : "нет")}");
    }
}

public class Product
{
    private double price;
    private double discount;

    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Цена не может быть отрицательной!");
                return;
            }
            price = value;
        }
    }

    public double Discount
    {
        get { return discount; }
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Скидка должна быть от 0 до 100!");
                return;
            }
            discount = value;
        }
    }

    public double FinalPrice => Price * (1 - Discount / 100);

    public string Name { get; set; } = "Без названия";

    public Product(double price, double discount)
    {
        Price = price;
        Discount = discount;
    }

    public void Show()
    {
        Console.WriteLine($"{Name}: {FinalPrice:F0} (скидка {Discount}%)");
    }
}
