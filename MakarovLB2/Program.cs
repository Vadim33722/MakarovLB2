using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    // базовый класс 
    class Животное
    {
        // поля 
        protected string _имя;
        protected int _возраст;

        // конструкторы 
        public Животное()
        {

        }

        public Животное(string n, int v)
        {
            _имя = n;
            if (v > 0) _возраст = v;
        }

        // свойства 
        public string Имя
        {
            get { return _имя; }
            set { _имя = value; }
        }

        public int Возраст
        {
            get { return _возраст; }
            set { if (value > 0) _возраст = value; }
        }

        // методы 
        public virtual void Показать()
        {
            Console.WriteLine("Животное: имя={0}, возраст={1}", _имя, _возраст);
        }

        public virtual void Голос()
        {
            Console.WriteLine("мычание");
        }
    }

    // производный класс – наследуется от класса Животное
    class Собака : Животное
    {
        // поля 
        protected string _кличка;

        // конструкторы 
        public Собака()
        {

        }

        public Собака(string n, int v, string k) : base(n, v)
        {
            _кличка = k;
        }

        // свойства 
        public string Кличка
        {
            get { return _кличка; }
            set { _кличка = value; }
        }

        // Методы 
        public override void Показать()
        {
            Console.WriteLine("Собака: вид={0}, возраст={1}, кличка={2}", _имя, _возраст, _кличка);
        }

        public override void Голос()
        {
            Console.WriteLine("Гав-Гав");
        }
    }

    // еще один производный класс – наследуется от класса Животное
    class Кошка : Животное
    {
        // поля
        protected string _окраска;

        // конструкторы
        public Кошка()
        {

        }

        public Кошка(string n, int v, string o) : base(n, v)
        {
            _окраска = o;
        }

        // свойства
        public string Окраска
        {
            get { return _окраска; }
            set { _окраска = value; }
        }

        // Методы
        public override void Показать()
        {
            Console.WriteLine("Кошка: имя={0}, возраст={1}, окраска={2}", _имя, _возраст, _окраска);
        }

        public override void Голос()
        {
            Console.WriteLine("Мяу-Мяу");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // создание объектов 
            Животное a = new Животное("Корова", 5);
            Собака dog = new Собака("Овчарка", 3, "Мухтар");
            Кошка cat = new Кошка("Дворовая", 2, "Серый");

            // сохраняем их в массиве
            Животное[] animals = new Животное[3];
            animals[0] = a;
            animals[1] = dog;
            animals[2] = cat;

            Console.WriteLine("Вывод данных из массива:");
            Console.WriteLine();

            // вызвать в цикле на выполнение переопределенные методы
            for (int i = 0; i < animals.Length; i++)
            {
                animals[i].Показать();
                animals[i].Голос();
                Console.WriteLine();
            }

            Console.ReadLine();
        }
    }
}
