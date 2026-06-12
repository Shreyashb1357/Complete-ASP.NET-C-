using Bank;
class Program
{
    static void PayAnnualInterest(params Account[] accounts)
    {
        foreach(Account acc in accounts)
        {
            //using 'as' operator for explicit type conversion, this operator yields 
            //null if the type of source is not compatible with the target type
            Profit p = acc as Profit;
            p?.Addinterest(12); //if(p != null) p.AddInterest(12);
        }
    }
    static void Main(string[] args)
    {
        Banker.Greet();
        Account Shreyash = Banker.Opensaving();
        Shreyash.Deposit(50000);
        Account Swaraj = Banker.Opencurrent();
        Swaraj.Deposit(65000);
        Account Pranav = Banker.Opensaving();
        Pranav.Deposit(80000);

        System.Console.WriteLine("The Shreyash Account ID : {0} and Balance : {1:0.00}", Shreyash.ID, Shreyash.Balance);
        System.Console.WriteLine("The Swaraj Account ID : {0} and Balance : {1:0.00}", Swaraj.ID, Swaraj.Balance);
        System.Console.WriteLine("The Swaraj Account ID : {0} and Balance : {1:0.00}", Pranav.ID, Pranav.Balance);
        System.Console.WriteLine("============================================================");

        if (args.Length > 0)
        {
            try
            {
                decimal payment = decimal.Parse(args[0]);
                System.Console.WriteLine("Shreyash sending money to Pranav : {0:0.00}", payment);
                Shreyash.Transferfund(payment, Pranav);
                System.Console.WriteLine("Payment successful!!");
            }
            catch (Insufficient)
            {
                System.Console.WriteLine("Shreyash Payment failed because insufficient funds!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error - {0}", ex.Message);
            }
        }
        else
        {
            Console.WriteLine("Paying annual interest...");
            PayAnnualInterest(Shreyash, Swaraj, Pranav);
        }
        Console.WriteLine("Jill's final Balance is {0:0.00}", Shreyash.Balance);
        Console.WriteLine("Jack's final Balance is {0:0.00}", Swaraj.Balance);
        Console.WriteLine("John's final Balance is {0:0.00}", Pranav.Balance);



    }
}