using System;
using System.Runtime.InteropServices;
using payroll;

class Program
{
    static double tax(Employee emp)
    {
        double i = emp.Income();
        return i > 10000 ? (i - 10000) * 0.15 : 0;
    }

    static double bonus(Employee? emp)
    {
        if (emp == null || emp is Salesperson)
            return 0;
        return 0.12 * emp.Income();
    }

    static void Main(string[] agrs)
    {
        Employee jack = new Employee(150, 50);
        Console.WriteLine("The income: {0:0.00} , tax: {1:0.00} , bonus : {2: 0.00}", jack.Income(), tax(jack), bonus(jack));
         bonus(null);

    }
}