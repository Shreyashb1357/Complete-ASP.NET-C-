namespace Emp;
class Employee
{
    private int hours;
    private float rate;

    public Employee(int h, float r)
    {
        hours = h;
        rate = r;
    }
    public Employee() : this(0, 50) { }

    public int Workdays
    {
        get
        {
            return hours / 8;
        }
        set { hours = value * 8; }
    }

    public float Dailywages
    {
        get { return 8 * rate; }
        set { rate = value / 8; }
    }

    public virtual double Income()
    {
        double payment = hours * rate;
        int ot = hours - 180;
        if(ot > 0)
            payment += 50 * ot;
        return payment;
    }
}