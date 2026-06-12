namespace payroll
{
    class Employee
    {
        private int hours;
        private float rate;

        public Employee(int h, float r)
        {
            hours = h;
            rate = r;
        }


        public int workday
        {
            get
            {
                return hours / 8;
            }

            set
            {
                hours = value * 8;
            }
        }

        public float dailywages
        {
            get { return rate * 8; }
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
}