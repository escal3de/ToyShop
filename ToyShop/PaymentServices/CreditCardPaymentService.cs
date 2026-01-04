using ToyShop.Interfaces;

namespace ToyShop.PaymentServices
{
    public class CreditCardPaymentService : IPaymentService
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid {amount} with credit card");
        }
    }
}