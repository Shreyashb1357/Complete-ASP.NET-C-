delegate double Interestrate(int period);

class Invest
{
    public double Installment { get; init; } = 50000;
    public int years { get; init; }

    public double Futurevalue(Interestrate ss)
    {
        double i = ss.Invoke(years) / 100;
        return (Installment / i) * (Math.Pow(1 + i, years) - 1);
    }
}