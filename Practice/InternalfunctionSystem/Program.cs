System.Console.WriteLine("Hello user!!");
Interval a = new Interval(7, 50);
System.Console.WriteLine("the time: {0} ", a.Time());
var b = a;
System.Console.WriteLine("the time: {0} ", b.Time());
var c = a + b;
System.Console.WriteLine("the time: {0} ", c.Time());
System.Console.WriteLine("========================================");
System.Console.WriteLine("the time: {0} ", a.ToString());
System.Console.WriteLine("the time: {0} ", b.ToString());
System.Console.WriteLine("the time: {0} ", c.ToString());
System.Console.WriteLine("========================================");

System.Console.WriteLine("The a to b reference : {0}", ReferenceEquals(a, b));
System.Console.WriteLine("The a to c reference : {0}", ReferenceEquals(a, c));
System.Console.WriteLine("The b to c reference : {0}", ReferenceEquals(b, c));

System.Console.WriteLine("========================================");

System.Console.WriteLine("The a and b is equal: {0}", a.GetHashCode() == b.GetHashCode());
System.Console.WriteLine("The a and c is equal: {0}", a.GetHashCode() == c.GetHashCode());
System.Console.WriteLine("The b and c is equal: {0}", b.GetHashCode() == c.GetHashCode());

System.Console.WriteLine("========================================");

System.Console.WriteLine("The a and b is equal: {0}", a.GetHashCode() == b.GetHashCode() && a.Equals(b));
System.Console.WriteLine("The a and c is equal: {0}", a.GetHashCode() == c.GetHashCode() && a.Equals(c));
System.Console.WriteLine("The b and c is equal: {0}", b.GetHashCode() == c.GetHashCode() && b.Equals(c));