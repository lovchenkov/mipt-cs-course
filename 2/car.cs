using System;

namespace CarsHw
{
    enum CarType
    {
        Tesla,
        Bmw,
        Lada
    }

    interface ICar
    {
        string GetDescription();
    }

    interface IElectric { }
    interface IMechanical { }

    interface IManual { }
    interface IAutomatical { }

    abstract class ACar : ICar
    {
        public string Brand { get; protected set; }
        public int Seats { get; protected set; }
        public string System { get; protected set; }

        public virtual string GetDescription()
        {
            return Brand + ": " + Seats + " мест, " + System;
        }
    }

    abstract class ElectricCar : ACar, IElectric
    {
        public int Battery { get; protected set; }

        public override string GetDescription()
        {
            return Brand + ": электрический автомобиль, " +
                   "батарея " + Battery + " квт/ч, " +
                   Seats + " мест, " + System;
        }
    }

    abstract class MechanicalCar : ACar, IMechanical
    {
        public int Tank { get; protected set; }

        public override string GetDescription()
        {
            return Brand + ": обычный автомобиль, " +
                   "бак " + Tank + " л, " +
                   Seats + " мест, " + System;
        }
    }

    class Tesla : ElectricCar, IAutomatical
    {
        public Tesla()
        {
            Brand = "Tesla";
            Seats = 5;
            System = "Андроид на борту";
            Battery = 75;
        }

        public override string GetDescription()
        {
            return Brand + ": электрический автомобиль с автоматической коробкой передач, " +
                   "батарея " + Battery + " квт/ч, " +
                   Seats + " мест, " + System;
        }
    }

    class Bmw : MechanicalCar, IAutomatical
    {
        public Bmw()
        {
            Brand = "BMW";
            Seats = 5;
            System = "мультимедиа и навигация";
            Tank = 70;
        }

        public override string GetDescription()
        {
            return Brand + ": обычный автомобиль с автоматической коробкой передач, " +
                   "бак " + Tank + " л, " +
                   Seats + " мест, " + System;
        }
    }

    class Lada : MechanicalCar, IManual
    {
        public int Gears { get; private set; }

        public Lada()
        {
            Brand = "Lada";
            Seats = 5;
            System = "простая мультимедиа";
            Tank = 50;
            Gears = 5;
        }

        public override string GetDescription()
        {
            return Brand + ": обычный автомобиль с механической коробкой передач на " +
                   Gears + " передач, бак " + Tank + " л, " +
                   Seats + " мест, " + System;
        }
    }

    static class CarFactory
    {
        public static ICar CreateCar(CarType type)
        {
            if (type == CarType.Tesla) return new Tesla();
            if (type == CarType.Bmw) return new Bmw();
            if (type == CarType.Lada) return new Lada();
            return null;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Введите марку автомобиля (Tesla, Bmw, Lada) или done для остановки ввода:");
                string input = Console.ReadLine();

                if (input == null) continue;

                input = input.Trim();

                if (input.Equals("done", StringComparison.OrdinalIgnoreCase))
                    break;

                CarType type;
                if (input.Equals("Tesla", StringComparison.OrdinalIgnoreCase))
                    type = CarType.Tesla;
                else if (input.Equals("Bmw", StringComparison.OrdinalIgnoreCase) ||
                         input.Equals("BMW", StringComparison.OrdinalIgnoreCase))
                    type = CarType.Bmw;
                else if (input.Equals("Lada", StringComparison.OrdinalIgnoreCase))
                    type = CarType.Lada;
                else
                {
                    Console.WriteLine("Неизвестная марка. Доступные: Tesla, Bmw, Lada.");
                    continue;
                }

                ICar car = CarFactory.CreateCar(type);
                Console.WriteLine(car.GetDescription());
            }
        }
    }
}