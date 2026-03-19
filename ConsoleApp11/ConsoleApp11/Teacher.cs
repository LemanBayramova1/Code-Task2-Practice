

namespace ConsoleApp11
{
    public class Teacher : Person2
    {
        private string _subject="";
        private int _experienceYear;
        private bool _isFullTime;

        public string Subject
        {
            get { return _subject; }
            set
            {
                if (value.Length != 0)
                    _subject = value;
                else
                    Console.WriteLine("Subject cannot be empty");
            }
        }

        public int ExperienceYear
        {
            get { return _experienceYear; }
            set
            {
                if (value >= 0)
                    _experienceYear = value;
                else
                    Console.WriteLine("Experience year cannot be negative");
            }
        }

        public bool IsFullTime
        {
            get { return _isFullTime; }
            set { _isFullTime = value; }
        }

        public Teacher(string name, string surname) : base(name, surname)
        {
            Console.WriteLine("Teacher first ctor");
        }


        public Teacher(string name, string surname, string subject, int experienceYear, bool isFullTime)
            : this(name, surname)
        {
            Subject = subject;
            ExperienceYear = experienceYear;
            IsFullTime = isFullTime;
            Console.WriteLine("Teacher second ctor");
        }
        public new void GetInfo()
        {
            Console.WriteLine($"Teacher: {Name} {Surname}, Subject: {Subject}, Experience: {ExperienceYear} years");
        }

        public void CheckFullTime()
        {
            if (IsFullTime)
                Console.WriteLine("This teacher is working full-time");
            else
                Console.WriteLine("This teacher is working part-time");
        }

        public void GetExperienceLevel()
        {
            if (ExperienceYear >= 0 && ExperienceYear <= 2)
                Console.WriteLine("Junior teacher");
            else if (ExperienceYear >= 3 && ExperienceYear <= 5)
                Console.WriteLine("Middle teacher");
            else if (ExperienceYear >= 6 && ExperienceYear <= 10)
                Console.WriteLine("Senior teacher");
            else if (ExperienceYear > 10)
                Console.WriteLine("Expert teacher");
        }
    }

}

