using Abstract_Constructor_Program;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Abstract_Constructor_Program
{
    abstract class Person
    {
        protected string name;
        private int age;

        public Person(string name, int age)
        {
            this.name = name;
            this.age = age;

            Console.WriteLine("Person Constructor is Called");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {name} and Age: {age}");
        }

        public abstract void Role();
    }

    class Student : Person
    {
        int rollno;

        public Student(string name, int age, int rollno) : base(name, age)
        {
            this.rollno = rollno;

            Console.WriteLine("Student Constructor is Called");
        }

        public void StudentRoll()
        {
            Console.WriteLine("Roll Number is: " + rollno);
        }

        public override void Role()
        {
            Console.WriteLine("I am a Student");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student("Anil", 22, 101);

            s.StudentRoll();
            s.DisplayInfo();
            s.Role();
        }
    }
}
