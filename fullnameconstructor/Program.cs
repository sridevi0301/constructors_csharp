using System;
class Name
{
    //default constructor
    public string Firstname;
    public string Secondname;
    public Name()
    {
        Firstname = "sri";
        Secondname = "Devi";
    }
    public string GetFullName()
    {
        return /*Firstname  + Secondname;*/ ($"{Firstname} {Secondname}");
    } 
}
public class Program
{
    public static  void Main(string[] args)
    {
        Name person = new Name();
        Console.WriteLine("Full name: " + person.GetFullName());
    }
}