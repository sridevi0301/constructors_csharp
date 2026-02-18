using System;
class Swapper
{
    //parameterized constructor
    public  void Swap (ref int a,  ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            int num1 = 10;
            int num2 = 20;
            Console.WriteLine("Before Swapping");
            Console.WriteLine("num1 = "+  num1);
            Console.WriteLine("num2 = "  + num2);
            Swapper swap = new Swapper();
            swap.Swap(ref num1, ref num2);
            Console.WriteLine("After Swapping");
            Console.WriteLine("num1 = "  + num1);
            Console.WriteLine("num2 = "  + num2);
        }
    }
}