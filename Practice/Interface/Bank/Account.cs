namespace Bank;
public abstract class Account
{
    public long ID { get; set; }
    public decimal Balance { get; set; }

    public abstract void Deposit(decimal amount);
    public abstract void Withdraw(decimal amount);
    
}