
void Greet()
{
    System.Console.WriteLine("Hello world");
}

delegate void mydeli();

mydeli d = Greet;
d();