using System;
using System.Collections.Generic;
using System.Linq;

//Транспорт
public abstract class Vehicle
{
    public string Brand { get; }
    public string Model { get; }
    public int Year { get; }

    //Конструктор
    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }
    //Метод запуска двигателя
    public void StartEngine() {
        Console.WriteLine($"{Brand} {Model} двигатель запущен.");
    }

    //Метод остановки двигателя
    public void StopEngine() {
        Console.WriteLine($"{Brand} {Model} двигатель остановлен.");
    }

    //Для удобства вывода информации
    public override string ToString()
    {
        return $"{Brand} {Model} ({Year})";
    }

// Производный класс Автомобиль
    public class Car : Vehicle
    {
        public int DoorCount { get; }
        public string TransmissionType { get; }

        //Конструктор
        public Car(string brand, string model, int year, int doorCount, string transmissionType)
            : base(brand, model, year)
        {
            DoorCount = doorCount;
            TransmissionType = transmissionType;
        }
        
        //Для вывода информации об автомобиле
        public override string ToString()
        {
            return base.ToString() + $" - Автомобиль, дверей: {DoorCount}, трансмиссия: {TransmissionType}";
        }
    }

// Производный класс Мотоцикл
public class Motorcycle : Vehicle
{
    public string BodyType { get; }
    public bool HasBox { get; }
    
    //Конструктор
    public Motorcycle(string brand, string model, int year, string bodyType, bool hasBox)
                : base(brand, model, year)
        {
            BodyType = bodyType;
            HasBox = hasBox;
        }
    //Для вывода информации о мотоцикле
    public override string ToString()
        {
            return base.ToString() + $" - Мотоцикл, тип кузова: {BodyType}, бокс: {(HasBox ? "есть" : "нет")}";
        }
}

// Класс Гараж
public class Garage
{
    public string Name { get; }
    private List<Vehicle> vehicles = new List<Vehicle>();

    public Garage(string name)
    {
        Name = name;
    }
    // 1-ый Метод
    public void AddVehicle(Vehicle vehicle)
        {
            vehicles.Add(vehicle);
            Console.WriteLine($"В гараж '{Name}' добавлено: {vehicle}");
        }
    // 2-ой Метод
    public void RemoveVehicle(Vehicle vehicle)
    {
        if (vehicles.Remove(vehicle))
            Console.WriteLine($"Из гаража '{Name}' удалено: {vehicle}");
        else
            Console.WriteLine($"Транспортное средство не найдено в гараже '{Name}'.");
    }
    //Берем из листа транспортные средства
    public IEnumerable<Vehicle> GetVehicles() => vehicles;
    
    //Для вывода о гараже
    public override string ToString()
        {
            return $"Гараж '{Name}', транспортных средств: {vehicles.Count}";
        }
}

// Класс Автопарк (композиция)
public class Fleet
{
    private List<Garage> garages = new List<Garage>();

    public void AddGarage(Garage garage)
    {
        garages.Add(garage);
        Console.WriteLine($"Добавлен гараж: {garage.Name}");
    }

    public void RemoveGarage(Garage garage)
    {
        if (garages.Remove(garage))
            Console.WriteLine($"Удален гараж: {garage.Name}");
        else
            Console.WriteLine($"Гараж не найден.");
    }

    public IEnumerable<Garage> GetGarages() => garages;

    //Поиск возвращает машины из всех гаражей, которые соответствуют условию
    public IEnumerable<Vehicle> FindVehicles(Func<Vehicle, bool> predicate)
        {
            return garages.SelectMany(g => g.GetVehicles()).Where(predicate);
        }
}

// Тест
class Program
{
    static void Main()
    {
        var car1 = new Car("Toyota", "Camry", 2020, 4, "Автомат");
        var car2 = new Car("Ford", "Focus", 2018, 5, "Механика");
        var moto1 = new Motorcycle("Yamaha", "MT-07", 2021, "Спорт", false);
        var moto2 = new Motorcycle("BMW", "R1250GS", 2022, "Турист", true);

        var garageA = new Garage("A");
        var garageB = new Garage("B");

        garageA.AddVehicle(car1);
        garageA.AddVehicle(moto1);
        garageB.AddVehicle(car2);
        garageB.AddVehicle(moto2);

        var fleet = new Fleet();
        fleet.AddGarage(garageA);
        fleet.AddGarage(garageB);


        foreach (var garage in fleet.GetGarages())
        {
            Console.WriteLine(garage);
            foreach (var vehicle in garage.GetVehicles())
                Console.WriteLine("  " + vehicle);
        }

 
        garageA.RemoveVehicle(moto1);

        fleet.RemoveGarage(garageB);

        // Поиск 
        var found = fleet.FindVehicles(v => v.Brand == "Toyota");
        foreach (var v in found)
            Console.WriteLine("  " + v);

        // Проверка запуска и остановки двигателя
        car1.StartEngine();
        car1.StopEngine();
        moto2.StartEngine();
        moto2.StopEngine();
    }
}
}