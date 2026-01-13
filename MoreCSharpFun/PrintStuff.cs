namespace MoreCSharpFun;

public class PrintStuff
{
    private string language;

    public PrintStuff()
    {
        language = "EN";
    }
    public PrintStuff(string temp) //Constructor
    {
        language = temp;
    }
    public void PrintName(string n)
    {
        if (language == "EN")
        {
            Console.WriteLine("Hello, " + n);
        }

        if (language == "PT")
        {
            Console.WriteLine("Oi, " + n); 
        }
        
    }
}