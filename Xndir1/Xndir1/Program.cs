using System;

public class Message
{
    public void Print(){
        Console.WriteLine("Generic message");
    }

}
public class ErrorMessage : Message
{
    public void print()
    {
        Console.WriteLine("Error occurred");
    }
}
public class SuccessMessage : Message
{
    public void print()
    {
        Console.WriteLine("Operation successful!");
    }

}
class Program
{
    static void Main()
    {
        Message send = new ErrorMessage();
        send.Print();
        send = new SuccessMessage();
        send.Print();
    }

}
