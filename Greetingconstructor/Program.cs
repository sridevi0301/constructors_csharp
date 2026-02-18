using System;
class Greeter
{
    //parameterized constructor
    public string name;
    public Greeter(string a)
    {
         name = a;
    }
    //default constructor
    /*public Greeter()
    {
        name = "Devi";
    }*/
    public void SayHello()
    {
    Console.WriteLine("Hello,"  + name);
    }
}
public class Program
{
    public static void Main(string[] args)
    {
       // Greeter g1 = new Greeter();
       Greeter g2 = new Greeter("Devi");
        //g1.SayHello();
        g2.SayHello();
    }
}
