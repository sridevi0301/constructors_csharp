using System;
class Student
{
    public string name;
    public int age;
     //default constructor
   // public Student()
   /* {
        name = "Devi";
        age = 22;
    }*/
    public Student(string a, int b)
    {
        name = a;
        age = b;
    }
    public void DisplayDetails()
    {
        Console.WriteLine("Student Name: " + name);
        Console.WriteLine("Student Age: " + age);
    }
}
public class Program
{
    public static void Main()
    {
        //Student s1 = new Student();
        Student s1 = new Student("Devi", 22);
        s1.DisplayDetails();
    }
}
