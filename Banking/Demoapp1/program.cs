using Bank;

class Program
{
    static void Payannualint(params Account[] accounts)
    {
        foreach(Account acc in accounts)
        {
            Profitable p = acc as Profitable;
            p?.Addinterest(12);
        }
    }



    static void Main(string[] args)
    {
        System.Console.WriteLine("================================================================");
        Banker.Greet();
        System.Console.WriteLine("================================================================");

        Account Shreyash = Banker.Opencurrent();
        Account Swaraj = Banker.Opensaving();
        Account Pranav = Banker.Opensaving();
        Shreyash.Deposit(20000);
        Swaraj.Deposit(15000);
        Pranav.Deposit(25000);
        System.Console.WriteLine("The Shreyash ID : {0} , Balance : {1}", Shreyash.Id, Shreyash.Balance);

        System.Console.WriteLine("The Swaraj id: {0} , Balance : {1} , ", Swaraj.Id, Swaraj.Balance);
        System.Console.WriteLine("The Pranav id: {0} , Balance : {1} , ", Pranav.Id, Pranav.Balance);
        System.Console.WriteLine("================================================================");

        if (args.Length > 0)
        {
            try
            {
                decimal payment = decimal.Parse(args[0]);
                System.Console.WriteLine("Shreyash Paying to Swaraj");
                Shreyash.Transferfund(payment, Swaraj);
                System.Console.WriteLine("Payment done...");
            }

            catch (InsufficientFundsException)
            {
                System.Console.WriteLine("The balance is not enough to tranfer money .........");
            }

            catch (Exception er)
            {
                System.Console.WriteLine("Error - {0}", er.Message);
            }
        }
        else {
            System.Console.WriteLine("Adding interest.");
            Payannualint(Shreyash, Swaraj, Pranav);
        }
        System.Console.WriteLine("The Shreyash ID : {0} , Balance : {1}", Shreyash.Id, Shreyash.Balance);

        System.Console.WriteLine("The Swaraj id: {0} , Balance : {1} , ", Swaraj.Id, Swaraj.Balance);

        System.Console.WriteLine("================================================================");

        
        System.Console.WriteLine("The Shreyash ID : {0} , Balance : {1}", Shreyash.Id, Shreyash.Balance);

        System.Console.WriteLine("The Swaraj id: {0} , Balance : {1} , ", Swaraj.Id, Swaraj.Balance);
        System.Console.WriteLine("The Pranav id: {0} , Balance : {1} , ", Pranav.Id, Pranav.Balance);
         System.Console.WriteLine("================================================================");





    }
}