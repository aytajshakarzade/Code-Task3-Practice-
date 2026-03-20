using System;

namespace Teacher_Management.Models
{
    public class Teacher : Person
    {
        private string _subject;
        private int _experienceyear;
        private bool _isFullTime;

        public string Subject
        {
            get
            {
                return _subject;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    Console.WriteLine("Subject boş ola bilməz");
                }
                else
                {
                    _subject = value;
                }
            }
        }

        public int ExperienceYear
        {
            get
            {
                return _experienceyear;
            }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("0-dan kiçik ola bilməz");
                }
                else
                {
                    _experienceyear = value;
                }
            }
        }

        public bool IsFullTime
        {
            get
            {
                return _isFullTime;
            }
            set
            {
                _isFullTime = value;
            }
        }

        public Teacher(string name, string surname)
            : base(name, surname)
        {
            Subject = "Təyin edilməyib";
            ExperienceYear = 0;
            IsFullTime = true;
        }

        public Teacher(string name, string surname, string subject, int experienceYear)
            : this(name, surname)
        {
            Subject = subject;
            ExperienceYear = experienceYear;
        }

        public void GetInfo()
        {
            Console.WriteLine($"Ad Soyad: {Name} {Surname}");
            Console.WriteLine($"Fənn: {Subject}");
            Console.WriteLine($"Təcrübə: {ExperienceYear} il");
            Console.WriteLine($"Ştat: {(IsFullTime ? "Tam ştat" : "Yarı ştat")}");
        }

        public void CheckFullTime()
        {
            if (IsFullTime)
            {
                Console.WriteLine("Bu müəllim tam ştat işləyir");
            }
            else
            {
                Console.WriteLine("Bu müəllim yarı ştat işləyir");
            }
        }

        public string GetExperienceLevel()
        {
            if (ExperienceYear >= 0 && ExperienceYear <= 2)
            {
                return "Junior müəllim";
            }
            else if (ExperienceYear >= 3 && ExperienceYear <= 5)
            {
                return "Middle müəllim";
            }
            else if (ExperienceYear >= 6 && ExperienceYear <= 10)
            {
                return "Senior müəllim";
            }
            else
            {
                return "Expert müəllim";
            }
        }
    }
}