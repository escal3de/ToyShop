using ToyShop.Interfaces;

namespace ToyShop.Utility
{
    public class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine($"Log: {message}");
        }
    }
}