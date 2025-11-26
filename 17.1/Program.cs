using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17._1
{
    using System;

    public interface IAnimal
    {
        void Speak();
        void Move();
    }

    public class Dog : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("Гав!");
        }

        public void Move()
        {
            Console.WriteLine("Бегу на лапах");
        }
    }

    public class Cat : IAnimal
    {
        public void Speak()
        {
            Console.WriteLine("Мяу!");
        }

        public void Move()
        {
            Console.WriteLine("Хожу тихо");
        }
    }

    class Program
    {
        static void Main()
        {
            IAnimal[] zoo = { new Dog(), new Cat() };

            foreach (var a in zoo)
            {
                a.Speak();
                a.Move();
                Console.WriteLine();
            }
        }
    }
}
