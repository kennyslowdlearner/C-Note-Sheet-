using System;

namespace inheritanceCSharp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inheritance SAMPLE");
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine();

            Console.Write("Enter a valid id number: ");
            int studentID = int.Parse(Console.ReadLine());

            Student student = new Student(studentName, studentID);
            Albert albert = new Albert(studentName, studentID);
            Hannah hannah = new Hannah(studentName, studentID);

            Console.WriteLine("\n");
            Console.WriteLine("Student ID: " + student.id);
            Console.WriteLine("Student Name: " + student.name);
            Console.WriteLine("Activity Log:\n");


            albert.math();
            hannah.filipino();

            

        }
    }


    //Parent class
    class Student
    {
        public int id;
        public string name;

        public Student(string studentName, int studentID)
        {
            name = studentName;
            id = studentID;
        }
        public void Study()
        {
            Console.WriteLine($"{name} is studying.");
        }

        public void goHome()
        {
            Console.WriteLine($"{name} already went home.");
        }
    }
    


    //Child class 1
    class Albert : Student
    {

        public Albert(string studentName, int studentID) : base(studentName, studentID) { }
        public void math()
        {
            Console.WriteLine($"{name} is studying Mathematics for exam later.");
        }

        public void science()
        {
            Console.WriteLine($"{name} is answering for his science quiz bowl.");
        }
    }

        //Child class 2
    class Hannah : Student
    {

        public Hannah(string studentName, int studentID) : base(studentName, studentID) { }
        public void english()
        {
            Console.WriteLine($"{name} is memorizing for their exam.");
        }

        public void filipino ()
        {
            Console.WriteLine($"{name} is practicing deklamasyon.");
        }
    }
}
