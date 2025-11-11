using System;

namespace lab7dod
{
    // Базовий клас (успадкування)
    class Transport
    {
        // Інкапсульоване поле
        protected string name;

        // Конструктор класу
        public Transport(string n)
        {
            name = n;
        }

        // Властивість для доступу до імені
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // Віртуальний метод (поліморфізм)
        public virtual void Move()
        {
            Console.WriteLine($"{name} рухається.");
        }
    }

    // Похідний клас — Автомобіль
    class Car : Transport
    {
        public Car(string n) : base(n) { }

        // Перевизначення методу
        public override void Move()
        {
            Console.WriteLine($"{name} їде по дорозі 🚗");
        }
    }

    // Похідний клас — Літак
    class Plane : Transport
    {
        public Plane(string n) : base(n) { }

        public override void Move()
        {
            Console.WriteLine($"{name} летить у небі ✈️");
        }
    }

    // Основна програма
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Демонстрація принципів ООП у C#\n");

            // Створення об'єктів
            Transport t = new Transport("Транспорт");
            Car c = new Car("BMW");
            Plane p = new Plane("Boeing");

            // Виклик методів (демонстрація поліморфізму)
            t.Move();
            c.Move();
            p.Move();

            // Використання властивості
            c.Name = "Audi";
            Console.WriteLine($"\nНазву змінено через властивість: {c.Name}");

            Console.WriteLine("\nКінець демонстрації");
            Console.ReadLine();
        }
    }
}
