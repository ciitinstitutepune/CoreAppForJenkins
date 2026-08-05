public class Program
{
    public void Add()
    {
        Console.WriteLine("Calling Add");
    }
    static void Main(string[] args)
    {
        Program p = new Program();
        p.Add();

    }
}
