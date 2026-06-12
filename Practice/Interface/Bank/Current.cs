namespace Bank;

class Current : Account
{
    public override void Withdraw(decimal amt)
    {
        Balance -= amt;
    }
    public override void Deposit(decimal amt)
    {
        if (Balance < 0)
            amt -= 1000;
        Balance += amt;
    }
    
}