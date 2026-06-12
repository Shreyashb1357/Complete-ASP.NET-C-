using System.Runtime.CompilerServices;

namespace Bank;
class Savingacc : Account , Profitable
{
    const decimal minbal = 5000;

    public Savingacc() {
        Balance = minbal;
    }

    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public sealed override void Withdraw(decimal amount)
    {
        if (Balance - amount < minbal)
            throw new InsufficientFundsException();
        Balance -= amount;
    }
    
    public decimal Addinterest(int months)
    {
        decimal Rate = Balance < 5 * minbal ? 3 : 4;
        decimal i = Balance * Rate * months / 1200;
        Balance += i;
        return i;
    }
}