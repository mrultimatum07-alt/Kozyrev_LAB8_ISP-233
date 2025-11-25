using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    internal class Person
    {
        private string name = "Tom";
        private int age = 1;
        public int Age { set { age = value; } }
        public string Name { get { return name; } }
        public void Print() => Console.WriteLine($"Name: {name} Age: {age}");
    }
}
