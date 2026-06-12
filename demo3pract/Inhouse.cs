namespace ads
{
    class Inhouse : Patient
    {
        private float discount;
        public Inhouse(int i, string n, Bedtype bt, int d, float dis) : base(i, n, bt, d)
        {
            discount = dis;
        }

        public double DisGetbill()
        {
            double at = (base.Getbill() > 5000) ? (base.Getbill() - (base.Getbill() * 0.05)) : base.Getbill();
            return at;
        }

    }
}