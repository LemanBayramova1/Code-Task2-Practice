using System.Xml.Linq;

namespace ConsoleApp11
{
    public class Program
    {
        static void Main(string[] args)
        {
            Teacher myTeacher = new Teacher("Ravan","Quliyev", "Programming", 1, false);

            myTeacher.GetInfo();
            myTeacher.CheckFullTime();
            myTeacher.GetExperienceLevel();

            Person student = new Person ("Leman", "Bayramova");
            student.GetInfo();

        }

    }
}

