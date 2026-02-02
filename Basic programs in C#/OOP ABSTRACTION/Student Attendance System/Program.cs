using System;

namespace Student_Attendance_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("STUDENT MANAGEMENT SYSTEM");
            Console.WriteLine();

            Console.Write("Enter number of present students: ");
            int absentNumber = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter teacher/faculty name: ");
            string faculty = Console.ReadLine();
            Console.Write("Enter grade advisory: ");
            string advisory = Console.ReadLine();

            Student student = new Present(faculty, advisory);
            Console.WriteLine(student.teacherInfo());
            Console.WriteLine();
            student.plusPoints();

            Present present = new Present(faculty, advisory);
            Console.WriteLine();
            present.plusPoints();
            present.thanksTeacher();

            Absent absent = new Absent (faculty, advisory);
            Console.WriteLine();
            absent.plusPoints();
            absent.thanksTeacher();
            
        }
    }

    interface Pluspoints
    {
        void plusPoints();
    }

    abstract class Student
    {
        private protected string teacherName;
        private protected string teacherAdvisory;

        public Student (string faculty, string advisory)
        {
            this.teacherName = faculty;
            this.teacherAdvisory = advisory;
        }

        public virtual void plusPoints()
        {
            Console.WriteLine("Everyone who are are present are given a perfect score in midterm exam!");
        }

        public virtual string teacherInfo()
        {
            return $"Faculty name: {this.teacherName} : Advisory name: {this.teacherAdvisory}";
        }

        public abstract void thanksTeacher();
    }

    internal class Present : Student
    {
        public Present (string faculty, string advisory) : base (faculty, advisory) {}

        public override void plusPoints()
        {
            Console.WriteLine("Students already received the perfect exam score.");
        }

        public override void thanksTeacher()
        {
            Console.WriteLine("Thank you teacher for the perfect grade this midterm!");
        }
    }

    internal class Absent : Student
    {
        public Absent(string faculty, string advisory) : base(faculty, advisory) { }

        public override void plusPoints()
        {
            Console.WriteLine("Students who are absent did not have a perfect score on their midterm exam.");
        }

        public override void thanksTeacher()
        {
            Console.WriteLine("Oh no! I got a failing marks:<.");
        }
    }


}
