using System;

namespace prelims_test_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double tax = 0, ntax = 0;
            double philhealth = 500.00;
            double net = 0;
            double pagibig = 0, cpg = 0;

            Console.WriteLine("WAGE-TAX Calculator");
            Console.Write("Enter Monthly Wage: ");
            double Salary = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"Gross Monthly Salary: {Salary}");

            if (Salary >= 0 && Salary <= 10000)
            {
                tax = 0 * Salary;
                ntax = tax;
                Console.WriteLine($"Tax: {tax}");
            }
            else if (Salary >=10001 && Salary <=30000)
            {
                tax = 0.1 * Salary;
                ntax = tax;
                Console.WriteLine($"Tax: {tax}");
            }
            else if (Salary >= 30001 && Salary <= 70000)
            {
                tax = 0.2 * Salary;
                ntax = tax;
                Console.WriteLine($"Tax: {tax}");
            }
            else if (Salary >=70001)
            {
                tax = 0.3 * Salary;
                ntax = tax;
                Console.WriteLine($"Tax: {tax}");
            }

            if (tax >= 0 && tax <=1500)
            {
                pagibig = tax * 0.15;
                cpg = pagibig;
                Console.WriteLine($"Pagibig Contribution: {pagibig}");
            }
            else if (tax >= 1501 && tax <=3000)
            {
                pagibig = tax * 0.25;
                cpg = pagibig;
                Console.WriteLine($"Pagibig Contribution: {pagibig}");
            }
            else if (tax >= 3001 && tax <= 6000)
            {
                pagibig = tax * 0.35;
                cpg = pagibig;
                Console.WriteLine($"Pagibig Contibution: {pagibig}");
            }
            else if (tax >= 6000)
            {
                pagibig = tax * 0.45;
                cpg = pagibig;
                Console.WriteLine($"Pagibig Contribution: {pagibig}");
            }

                Console.WriteLine($"PhilHealth: {philhealth}");

            net = Salary - (cpg + ntax + philhealth);
            Console.WriteLine($"Net Income: {net}");
        }
    }
}
