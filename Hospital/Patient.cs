namespace Hosp;
using System;

enum bedtype {Eco, Premium, Delux}
class Patient
{
    private long pid = DateTime.Now.Ticks % 1000000;
    private string pname;
    bedtype btp;
    private int nday;

    public Patient(long i, string n, bedtype b, int d)
    {
        pid = i;
        pname = n;
        btp = b;
        nday = d;
    }

    public void Greet()
    {
        System.Console.WriteLine("Welcome to Hospital");
    }

    public void Print()
    {
        System.Console.WriteLine("The patient Name: {0} , ID : {1} , Bedtype : {2} , No of Days: {3}", pname, pid, btp, nday);
    }

    public double Getperdayprice()
    {
        switch (btp)
        {
            case bedtype.Eco:
                return 200;
            case bedtype.Delux:
                return 350;
            case bedtype.Premium:
                return 500;
            default:
                return 0;
        }
    }

    public virtual double Getbill()
    {
        double amt = nday * Getperdayprice();
        return amt;
    }
    
}