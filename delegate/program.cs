class Program
{
    static double Safescheme(int p)
    {
        return p > 3 ? 8 :6;
    }


    static void Main(string[] args)
    {
        Invest a = new Invest
        {
            Installment = double.Parse(args[0]),
            years = int.Parse(args[1])
        };
        System.Console.WriteLine("The future value will be : {0:0.00}", a.Futurevalue(Safescheme));
        double b = 8;
        System.Console.WriteLine("The future value will be : {0:0.00}", a.Futurevalue(n => b + 0.25*n));
    }
}