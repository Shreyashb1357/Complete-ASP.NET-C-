using Emp;
class Program
{
    static double Incometax(Employee em)
    {
        double i = em.Income();
        return i > 10000 ? 0.15 * (i - 10000) : 0;
    }
    static double Bonus(Employee? em)
    {
        if (em == null || em is Salesperson)
            return 0;
        return 0.12 * em.Income();
    }
    static void Main()
    {
        Employee a = new Employee();
        a.Dailywages = 53;
        a.Workdays = 151;
        System.Console.WriteLine("The income is : {0:0.00}", a.Income());
        System.Console.WriteLine("The income Tax is : {0:0.00}", Incometax(a));
        System.Console.WriteLine("The income bonus is : {0:0.00}", Bonus(a));
        System.Console.WriteLine("===========================================");
        var b = new Salesperson(412, 50, 400);
        System.Console.WriteLine("The sales income = {0:0.00}", b.Income());
         System.Console.WriteLine("The income Tax is : {0:0.00}", Incometax(b));
        System.Console.WriteLine("The income bonus is : {0:0.00}", Bonus(b));
        

    }
}