using Teacher_Management.Models;

namespace Teacher_Management
{
    class Program
    {
        static void Main(string[] args)
        {
            Teacher teacher1 = new Teacher("Aytaj", "Shakarzade");
            teacher1.GetInfo();
            teacher1.CheckFullTime();

            Teacher teacher2 = new Teacher("Leyla", "Hesenova", "Riyaziyyat", 7);
            teacher2.IsFullTime = false;
            teacher2.GetInfo();
            teacher2.CheckFullTime();

            Teacher junior = new Teacher("Aysel", "Quliyeva", "Fizika", 1);
            Teacher middle = new Teacher("Nigar", "Seferova", "Kimya", 4);
            Teacher senior = new Teacher("Kamran", "Aliyev", "Tarix", 8);
            Teacher expert = new Teacher("Resid", "Mammadov", "Informatika", 15);

            Console.WriteLine(junior.Name + " " + junior.Surname + ": " + junior.GetExperienceLevel());
            Console.WriteLine(middle.Name + " " + middle.Surname + ": " + middle.GetExperienceLevel());
            Console.WriteLine(senior.Name + " " + senior.Surname + ": " + senior.GetExperienceLevel());
            Console.WriteLine(expert.Name + " " + expert.Surname + ": " + expert.GetExperienceLevel());
        }
    }
}