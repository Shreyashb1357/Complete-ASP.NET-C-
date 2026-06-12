using Stack;
class Program
{
    static void Print(Stackreader<object> ss)
    {
        while (ss.Length > 0)
            System.Console.WriteLine(ss.Pop());
    }
    static void Main(string[] args)
    {
        var a = new Simplestack<string>();
        a.Push("Sunday");
        a.Push("Monday");
        a.Push("Tuesday");
        a.Push("Wednesday");
        a.Push("Thursday");
        a.Push("Friday");
        a.Push("Saturday");
        Print(a);

        var b = new Simplestack<Interval>();
        b.Push(new Interval(7, 14));
        b.Push(new Interval(6, 14));
        b.Push(new Interval(5, 14));
        b.Push(new Interval(4, 14));
        b.Push(new Interval(3, 14));
        b.Push(new Interval(2, 24));
        Print(b);
    }
}