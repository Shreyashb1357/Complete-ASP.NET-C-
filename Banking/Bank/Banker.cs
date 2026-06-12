namespace Bank;
public static class Banker 
{
    private static long num = DateTime.Now.Ticks % 1000000;

    public static void Greet()
    {
        System.Console.WriteLine("Welcome to Shreyash Bhoite Private Limited Bank.");
    }

    public static Account Opencurrent()
    {
        Currentacc acc = new Currentacc();
        acc.Id = ++num + 1000000;
        return acc;
    }

    public static Account Opensaving()
    {
        var acc = new Savingacc();
        acc.Id = ++num + 1000000;
        return acc;
    }
    

    public static bool Transferfund(this Account source, decimal amount, Account targe)
    {
        if (ReferenceEquals(source, targe))
            return false;
        source.Withdraw(amount);
        targe.Deposit(amount);
        return true;
    }
}