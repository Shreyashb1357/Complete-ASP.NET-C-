namespace Bank;
class Currentacc : Account
{
    public override void Deposit(decimal amount)
    {
        if (Balance < 0)
            amount -= 500;
        Balance += amount;
    }
     public override void Withdraw(decimal amount)
    {
        Balance -= amount;
    }
}