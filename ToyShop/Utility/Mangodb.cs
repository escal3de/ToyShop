using ToyShop.Interfaces;
using ToyShop.Main;

namespace ToyShop.Utility
{
    public class Mangodb : IMangodb
    {
        private readonly ILogger _logger;

        public Mangodb(ILogger logger)
        {
            _logger = logger;
        }

        public void Add(Item item)
        {
            _logger.Log($"Adding {item.Name} with {item.Price}");
        }
    }
}