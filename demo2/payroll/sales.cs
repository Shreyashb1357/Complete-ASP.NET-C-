using System;

namespace payroll
{
    class Salesperson : Employee
    {
        public double Sales { get; set; }
        public Salesperson(int a, float d, double s) : base(a, d)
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
}