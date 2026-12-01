using System.Security.Cryptography.X509Certificates;

namespace abstract_task
{
    #region TASK1



    //public abstract class Device
    //{
    //    protected Device(string model, string characteristics)
    //    {
    //        Model = model;
    //        Characteristics = characteristics;
    //    }

    //    public string Model { get; set; }
    //    public string Characteristics { get; set; }

    //    public abstract void Sound();

    //    public virtual void Show()
    //    {
    //        Console.WriteLine($"Model: {Model}");
    //    }
    //    public virtual void Desc()
    //    {
    //        Console.WriteLine($"Characteristics: {Characteristics}");
    //    }

    //}

    //public class Kettle:Device
    //{
    //    public Kettle(string model, string characteristics):base(model, characteristics)
    //    {

    //    }


    //    public override void Sound()
    //    {
    //        Console.WriteLine("fisfisfis");

    //    }
    //}
    //public class Microwave:Device
    //{
    //    public Microwave(string model, string characteristics) : base(model, characteristics)
    //    {

    //    }
    //    public override void Sound()
    //    {
    //        Console.WriteLine("bip - bip");
    //    }
    //}
    //public class Car:Device
    //{
    //    public Car(string model, string characteristics) : base(model, characteristics)
    //    {

    //    }

    //    public override void Sound()
    //    {
    //        Console.WriteLine("gin gin ");
    //    }
    //}
    //public class Steamboat:Device
    //{
    //    public Steamboat(string model, string characteristics) : base(model, characteristics)
    //    {

    //    }
    //    public override void Sound()
    //    {
    //        Console.WriteLine("duuuutt");
    //    }
    //}





    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        Device[] devices = new Device[4]
    //        {
    //    new Kettle("Bosch TWK3", "1.7 litr, 2200 W"),
    //    new Microwave("Samsung MS23", "23 litr, 800 W"),
    //    new Car("BMW M5", "4.4 motor, 600 HP"),
    //    new Steamboat("Titanic", "Buxarla isleyen gemi")
    //        };

    //        foreach (var device in devices)
    //        {
    //            device.Show();
    //            device.Desc();
    //            device.Sound();

    //            Console.WriteLine("----------------------");
    //        }
    //    }

    #endregion


    public abstract class Shape
    {
        public abstract double Area();
    }


    public class Rectangle:Shape
    {
        public Rectangle(double width, double length)
        {
            Width = width;
            Length = length;
        }

        public double Width { get; set; }
        public double Length { get; set; }

        public override double Area()
        {
            return Width * Length;
        }


    }

    public class Circle:Shape
    {
        public Circle(double radius)
        {
            Radius = radius;
        }

        public double Radius { get; set; }


        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }

    }

    public class RightTriangle:Shape
    {
        public double Base { get; set; }
        public double Height { get; set; }

        public RightTriangle(double baseValue, double height)
        {
            Base = baseValue;
            Height = height;
        }

        public override double Area()
        {
            return Base * Height / 2;
        }
    }

    public class Trapezium:Shape
    {
        public double A { get; set; }
        public double B { get; set; }
        public double Height { get; set; }

        public Trapezium(double a, double b, double height)
        {
            A = a;
            B = b;
            Height = height;
        }

        public override double Area()
        {
            return (A + B) * Height / 2;
        }

    }



    internal class Program
    {
        static void Main(string[] args)
        {




            Shape[] shapes = new Shape[4]
  {
        new Rectangle(10, 5),
        new Circle(7),
        new RightTriangle(8, 6),
        new Trapezium(5, 9, 4)
  };

            foreach (var shape in shapes)
            {
                Console.WriteLine($"Area: {shape.Area()}");
            }



        }

    }
}
