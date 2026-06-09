
public interface ILogWriter
{
    void Write(string message);
}
public class ConsoleLogWriter : ILogWriter
{
    public void Write(string message)
    {
        Console.WriteLine(message);
    }
}