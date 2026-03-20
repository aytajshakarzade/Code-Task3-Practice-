using System;
using System.Collections.Generic;
using System.Text;

namespace Teacher_Management.Models
{
    public class Person
    {
        private string _name;
        private string _surname;
        public string Name
        {
            get
            {
                return _name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Name boş ola bilməz");
                }
                else
                {
                    _name = value;
                }
            }
        }
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Surname boş ola bilməz");
                }
                else
                {
                    _surname = value;
                }
            }
        }
        public Person(string name, string surname)
        {
            Name = name;
            Surname = surname;
        }

    }
}
