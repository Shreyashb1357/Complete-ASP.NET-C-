class Interval(int min, int sec)
{
    private int Minute { get; set; } = min + sec / 60;
    private int Second { get; set; } = sec % 60;

    public int Time()
    {
        return 60 * Minute + Second;
    }

    public override string ToString()
    {
        if (Second < 10)
            return Minute + ":0" + Second;
        return Minute + ":" + Second;
    }

    public override int GetHashCode()
    {
        return Minute + Second;
    }

    public override bool Equals(object other)
    {
        if (other is Interval)
        {
            Interval th = (Interval)other;  //explicit down cast
            return Minute == th.Minute && Second == th.Second;
        }
        return false;
    }


    public static Interval operator +(Interval l, Interval r)
    {
        return new Interval(l.Minute + r.Minute, l.Second + r.Second);
    }
    
}