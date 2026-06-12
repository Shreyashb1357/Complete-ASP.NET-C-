namespace Bank;

class Saving : Account, Profit
{
    decimal Minbal = 5000;
    public Saving() { Balance = Minbal; }

    public override void Deposit(decimal amt)
    {
        Balance += amt;
    }

    public sealed override void Withdraw(decimal amt)
    {
        if (Balance < Minbal)
            throw new Insufficient();
        Balance -= amt;
    }

    public decimal Addinterest(int months)
    {
        decimal rate = Balance < 5 * Minbal ? 3 : 4;
        decimal interest = Balance * rate * months / 1200;
        Balance += interest;
        return interest;
    }

}