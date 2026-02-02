using System;
using System.Runtime.CompilerServices;

namespace Wk7HomeWork
{
    class Program
    {
        static void Main(string[] args)
        {
            int choice, subjects;
            double grade, sum = 0;
            double wage, workingHours;
            string firstName, lastName;
            char option;

            try
            {

            
            do
            {
                Console.WriteLine("GPA and Wage Calculator\n");
                Console.WriteLine("Please choose category: ");
                Console.WriteLine("1. Student");
                Console.WriteLine("2. Worker");
                Console.Write("Enter category here: ");
                choice = Convert.ToInt32(Console.ReadLine());

                Console.Write("Enter first name: ");
                firstName = Console.ReadLine();
                Console.Write("Enter last name: ");
                lastName = Console.ReadLine();


                Human human = new Human(firstName, lastName);


                switch (choice)
                {
                    case 1:
                        Console.Write("Enter number of subjects: ");
                        subjects = Convert.ToInt32(Console.ReadLine());

                        for (int a = 1; a <= subjects; a++)
                        {
                            Console.Write($"Enter grade for subject {a}: ");
                            grade = double.Parse(Console.ReadLine());

                            sum += grade;
                        }


                        Student student = new Student(firstName, lastName, subjects, sum);
                        student.calculateGrade();
                        break;

                    case 2:

                        Console.Write("Enter daily wage (PhP): ");
                        wage = double.Parse(Console.ReadLine());
                        Console.Write("Enter working hours each day: ");
                        workingHours = double.Parse(Console.ReadLine());

                        Worker worker = new Worker(firstName, lastName, wage, workingHours);
                        worker.calculateWage();

                        break;

                    default:

                        Console.WriteLine("Please enter the number shown above. Try again.");
                        break;

                }

                Console.Write("Do you want to use it again? (Y/N): ");
                option = Convert.ToChar(Console.ReadLine());
            } while (option == 'y' || option == 'Y');

            }
            catch(FormatException)
            {
                Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------");
                Console.WriteLine("System error detected! Please make sure to input the corresponding value or information base on what is asked.");
                Console.WriteLine("Try again.");
                Console.WriteLine("\n--------------------------------------------------------------------------------------------------------------");
            }
        }

    }

    internal class Human
    {
        private protected string firstName;
        private protected string lastName;

        public string firstname
        {
            get { return this.firstName; }
            set { this.firstName = value; }
           
        }

        public string lastname
        {
            get { return this.lastName;  }
            set { this.lastName = value;  }
        }

        public Human(string firstName,  string lastName) //constructor
        {
            this.firstName = firstName;
            this.lastName = lastName;
        }

        internal void baseMethod()
        {
            Console.WriteLine("\n________________________________________________");
            Console.WriteLine("Result: \n");
            Console.WriteLine($"Name: {this.firstName} {this.lastName}");
        }

    }

    internal class Student : Human
    {
        private double totalGrade;
        private double subjects;
        private double average;

        public double TotalGrade
        {
            get { return this.totalGrade; }
            set { this.totalGrade = value;  }
        }
        public double Subjects
        {
            get { return this.subjects; }
            set { this.subjects = value; }
        }
        public double Average
        {
            get { return this.average; }
            set { this.average = value; }
        }
        public Student(string firstName, string lastName, double subject, double sum) : base(firstName, lastName)
        {
            this.totalGrade = sum;
            this.subjects = subject;
        }
        internal void calculateGrade () 
        {
            average = this.totalGrade / this.subjects;

            base.baseMethod();
            Console.WriteLine("Status: Student");
            Console.WriteLine($"Subjects taken: {this.subjects}");
            Console.WriteLine("Total grade: " + Math.Round(this.totalGrade, 2));
            Console.WriteLine($"Final GPA: " + Math.Round( this.average, 2));
            Console.WriteLine("________________________________________________\n\n");
        }

    }

    internal class Worker : Human
    {
        private double dailyWage;
        private double workingHours;
        private double perHourRate;
        private double perWeekRate;
        private double perMonthRate;
        private double per15DaysRate;

        public Worker (string firstName, string lastName, double wage, double workingHours) : base (firstName, lastName)
        {
            this.dailyWage = wage;
            this.workingHours = workingHours;
        }

        public double DailyWage
        {
            get { return this.dailyWage; }
            set { this.dailyWage = value; }
        }

        public double WorkingHours
        {
            get { return this.workingHours; }
            set { this.workingHours = value; }
        }

        public double PerHourRate
        {
            get { return this.perHourRate; }
            set { this.perHourRate = value; }
        }

        public double PerWeekRate
        {
            get { return this.perWeekRate; }
            set { this.perWeekRate = value; }
        }

        public double PerMonthRate
        {
            get { return this.perMonthRate; }
            set { this.perMonthRate = value; }
        }

        public double Per15Days
        {
            get { return this.per15DaysRate; }
            set { this.per15DaysRate = value; }
        }
        internal void calculateWage()
        {
            perHourRate = this.dailyWage / this.workingHours;
            perWeekRate = this.dailyWage * 5;
            perMonthRate = this.perWeekRate * 4;
            per15DaysRate = this.perMonthRate / 2;

            base.baseMethod();
            Console.WriteLine("Status: Worker");
            Console.WriteLine($"Hours worked: {this.workingHours}");
            Console.WriteLine($"Daily wage: {this.dailyWage}");
            Console.WriteLine($"Rate per hours: PhP {Math.Round(this.perHourRate, 2)}");
            Console.WriteLine($"Rate per week: PhP {Math.Round(this.perWeekRate, 2)}");
            Console.WriteLine($"Rate per month: PhP {Math.Round(this.perMonthRate, 2)}");
            Console.WriteLine($"Rate per 15 days: PhP {Math.Round(this.per15DaysRate, 2)}");
            Console.WriteLine("________________________________________________\n\n");

        }
    }
}