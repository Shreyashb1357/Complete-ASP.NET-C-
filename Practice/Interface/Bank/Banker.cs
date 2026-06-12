namespace Bank;
public static class Banker
{
    public static long aid = DateTime.Now.Ticks % 1000000;

    public static void Greet()
    {
        System.Console.WriteLine("Welcome to Shreyash Bank.....");
        System.Console.WriteLine("------------------------------");
    }
    public static Account Opencurrent()
    {
        var a = new Current();
        a.ID = ++aid + 1000000;
        return a;
    }
    public static Account Opensaving()
    {
        Saving b = new Saving();
        b.ID = ++aid + 1000000;
        return b;
    }

    public static bool Transferfund(this Account source, decimal amt, Account target)
    {
        if (ReferenceEquals(source, target))
            return false;
        source.Withdraw(amt);
        target.Deposit(amt);
        return true;
    }
}