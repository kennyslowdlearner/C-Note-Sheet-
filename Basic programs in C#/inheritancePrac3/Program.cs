using System;

namespace inheritancePrac3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("INHERITANCE Poject 3\n");

            int choice = 0;
            Console.WriteLine("Please choose category (1 - 3): ");

            do
            {
                Console.WriteLine("1. Student");
                Console.WriteLine("2. Teacher");
                Console.WriteLine("3. Staff");
                Console.Write("Enter choice: ");
                choice = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("\n");

            } while (choice < 1 || choice > 3);

            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            Console.Write("Enter age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Person person = new Person(name, age);

            switch (choice)
            {
                case 1:
                    Student student = new Student(name, age);

                    Console.Write("Enter grade: ");
                    int grade = Convert.ToInt32(Console.ReadLine());

                    student.introduce();
                    student.studentLevel(grade);
                    
                    break;

                case 2:
                    Teacher teacher = new Teacher(name, age);

                    Console.Write("Enter subject: ");
                    string subject = Console.ReadLine();

                    teacher.Subject(subject);
                    teacher.introduce();

                    break;

                case 3:
                    Staff staff = new Staff(name, age);

                    Console.Write("Enter position: ");
                    string position = Console.ReadLine();

                    staff.introduce();
                    staff.Position(position);

                    break;
            }

        }

        class Person
        {
            public string Name;
            public int Age;

            public Person(string name, int age)
            {
                Name = name;
                Age = age;
            }

            public virtual void introduce()
            {
                Console.WriteLine($"Hello, my name is {Name}, I am {Age} years old.");
            }
        }

        class Student : Person
        {
            public Student(string name, int age) : base(name, age) { }
            public int grade;
            public void studentLevel(int grade)
            {
                Console.WriteLine($"I am a student in grade {grade}");
            }

            public override void introduce()
            {
                Console.WriteLine($"Hello, my name is {Name}, I am {Age} years old.");
            }
        }

        class Teacher : Person
        {
            public Teacher(string name, int age) : base(name, age) { }

            public void Subject(string subject)
            {
                Console.WriteLine($"I am a teacher of {subject}");
            }
            public override void introduce()
            {
                Console.WriteLine($"Hello, my name is {Name}, I am {Age} years old.");
            }
            
        }

        class Staff : Person
        {
            public Staff(string name, int age) : base(name, age) { }


            public override void introduce()
            {
                Console.WriteLine($"Hello, my name is {Name}, I am {Age} years old.");
            }
            public void Position(string position)
            {
                Console.WriteLine($"I work in the {position} department.");
            }
        }
    }
}
