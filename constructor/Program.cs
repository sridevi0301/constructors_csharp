using System;
class Calculator
{ 
    public int a;
    public int b;
    /*public Calculator(int i, int j)
   // {
      //  a=i;
      //  b=j;
   // }*/
   public Calculator()
   {
    a=5;
    b=6;
   }
    public int Add()
    {
        return a+b;
    }
    public int Sub()
    {
        return a-b;
    }
}
public class Program
{
    public static void Main()
    {
        Calculator  casio = new Calculator();
       // Calculator casio = new Calculator(5,6);
        int sum = casio.Add();
        Console.WriteLine("Addition: " + sum);
        int subtract = casio.Sub();
        Console.WriteLine("Subtraction: " + subtract);
    }
}
