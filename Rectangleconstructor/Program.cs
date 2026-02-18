using System;
class Rectangle
{
    public  double length;
    public double breadth;
    //default constructor
    //public Rectangle()
    //{
        //length = 8;
        //breadth = 10;
    //}
    public Rectangle(double a, double b)
    {
        length = a;
        breadth = b;
    }
    public void GetArea()
    {
        double area = length * breadth;
        Console.WriteLine("Area: " + area);
    }
}
public class Program
{
    public static void Main()
    {
       // Rectangle r1 = new Rectangle();
       Rectangle r2 = new Rectangle(8,10);
        //r1.GetArea();
        r2.GetArea();
    }
}