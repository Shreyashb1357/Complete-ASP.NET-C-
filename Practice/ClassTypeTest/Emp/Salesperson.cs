namespace Emp;
class Salesperson : Employee
{
    public double Sales { get; set; }

    public Salesperson(int h, float r, double s) : base(h, r)
    {
        Sales = s;
    }
    
    public override double Income()
    {
    double payment = base.Income();
    if(Sales >= 25000)
        payment += 0.05 * Sales;
    return payment;
    }

}