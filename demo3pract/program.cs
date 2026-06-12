using System;
using ads;
class Program
{
    static void Main(string[] args)
    {
        Patient raj = new Patient(1, "raj", Bedtype.delux, 5);
        Console.WriteLine("The patient details: {0} ", raj.Getbill()); 

    }
}