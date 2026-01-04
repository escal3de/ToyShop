using Microsoft.Extensions.DependencyInjection;
using ToyShop.Interfaces;
using ToyShop.Main;
using ToyShop.PaymentServices;
using ToyShop.Utility;

namespace ToyShop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var serviceCollection = new ServiceCollection();

            serviceCollection
                .AddTransient<Shop>()
                .AddTransient<ILogger, ConsoleLogger>()
                .AddTransient<IMangodb, Mangodb>()
                .AddTransient<IPaymentService, CreditCardPaymentService>();
            
            var serviceProvider = serviceCollection.BuildServiceProvider();
            
            var shopService = serviceProvider.GetRequiredService<Shop>();
            
            shopService.BuyItem(new Item("Teddy Bear", 100m));
        }
    }
}