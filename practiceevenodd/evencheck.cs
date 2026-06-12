delegate bool Check(int num);

class Evenood
{
    public static bool Even(int num)
    {
        return num % 2 == 0;
    }
    public static bool Odd(int num)
    {
        return num % 2 != 0;
    }

}

class Program 
{
    static Check a = Evenood.Even;
    static Check b = Evenood.Odd;

    static void Main(string[] args)
    {
        int num = int.Parse(args[0]);
        System.Console.WriteLine($"{b(num)}");
    }
}