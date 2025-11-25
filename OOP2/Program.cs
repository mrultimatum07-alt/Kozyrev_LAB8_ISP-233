using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
namespace OOP2
{

    internal class Program
    {
        public int X;
        public int Y;
        public struct Point2D
        {
            public int X;
            public int Y;
            public Point2D(int x, int y)
            {
                X = x;
                Y = y;

            }
            public double DistanseTo(Point2D other)
            {
                int dx = X - other.X;
                int dy = Y - other.Y;
                return Math.Sqrt(dx * dx + dy * dy);
            }
            
            private static void Main(string[] args)

            {
                var p1 = new Point2D(10, 20);
                var p2 = new Point2D(13, 24);
                Console.WriteLine($"Расстояние: {p1.DistanseTo(p2):F2}");

                //Company microsoft = new("Microsoft");
                //Person tom = new("Tom",microsoft);
                //tom.Print();
                //Person tom = new Person("Tom");
                //tom.Print();
                //Person garen = new Person();
                //garen.name = "Гарен";
                //garen.Print();

                //Person garen;
                //garen.name = "Гарен";
                //garen.age = 25;
                //garen.Print();

                //Person timo = new Person();
                //timo.Print();

                //Person ahri = new();
                //Person brand = new("Brand");
                //Person darius = new("Darius", 25);
                //ahri.Print();
                //brand.Print();
                //darius.Print();

                //int a = 5;
                //int b = a;
                //b = 10;
                //Console.WriteLine(a);
                //Console.WriteLine(b);

                //    Person p1 = new Person();
                //    p1.name = "Denis";
                //    Person p2 = p1;
                //    p2.name = "Anton";
                //    Console.WriteLine(p1.name);
                //    Console.WriteLine(p2.name);

                //void Example()
                //{
                //    int x = 5;
                //    int[] arr = new int[1000];
                //}





            }
        } } }



    //struct Person
    //{
    //public string name; public int age;
    //public Person(string name = "Tom", int age = 1)
    //{
    //    this.name = name; this.age = age;
    //}
    //public void Print() => Console.WriteLine($"Имя: {name} Возраст: {age}");

    //public string name; public int age;
    //public Person()
    //{
    //    name = "UndeFined"; 
    //    age = 18;
    //}
    //public void Print() => Console.WriteLine($"Имя: {name} Возраст: {age}");

    //}
    //class Person
    //{
    //    public string? name;
    //}
//namespace Base
//{
//    class Person
//    {
//        string name;
//        public Person(string name) => this.name = name;
//        public void Print() => Console.WriteLine($"Имя: {name}");
//    }
//}


        
       
  



