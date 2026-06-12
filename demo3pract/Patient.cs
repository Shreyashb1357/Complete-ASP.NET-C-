using System;

namespace ads
{
    enum Bedtype { economy, premuim, delux }

    class Patient
    {
        private int pid;
        private string? ptname;
        private Bedtype btp;
        private int nodays;

        public Patient(int i, string n, Bedtype b, int d)
        {
            pid = i;
            ptname = n;
            btp = b;
            nodays = d;
        }

        public double Getpriceday()
        {
            int p=0;
            switch (btp)
            {
                case Bedtype.delux:
                    p = 500;
                    break;

                case Bedtype.premuim:
                    p = 350;
                    break;

                case Bedtype.economy:
                    p = 200;
                    break;
            }
            return p;    
        }

        public double Getbill()
        {
            double amount = nodays * Getpriceday();
            return amount;
        }
    }
}