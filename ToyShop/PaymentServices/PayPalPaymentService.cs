using ToyShop.Interfaces;

namespace ToyShop.PaymentServices
{
    public class PayPalPaymentService : IPaymentService
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} via PayPal");
        }
    }
}