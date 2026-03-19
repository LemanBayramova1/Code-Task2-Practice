using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp11
{

    public class Person2
    {
        private string _name;
        private string _surname;

        public string Name
        {
            get { return _name; }
            set
            {
                if (value.Length != 0)
                    _name = value;
                else
                    Console.WriteLine("Name cannot be empty");
            }
        }

        public string Surname
        {
            get { return _surname; }
            set
            {
                if (value.Length != 0)
                    _surname = value;
                else
                    Console.WriteLine("Surname cannot be empty");
            }
        }
            public void GetInfo()
        {
            Console.WriteLine($"Ad:{Name},Soyad:{Surname}");
        }
        

        public Person2(string name, string surname)
        {
            _name = name;
            _surname = surname;
            Console.WriteLine("Person ctor");
        }
    }
}

