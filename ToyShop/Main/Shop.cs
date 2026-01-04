using ToyShop.Interfaces;

namespace ToyShop.Main
{
    public class Shop
    {
        private readonly IPaymentService _paymentService;
        private readonly IMangodb _mangodb;

        public Shop(IPaymentService paymentService, IMangodb mangodb)
        {
            _paymentService = paymentService;
            _mangodb = mangodb;
        }

        public void BuyItem(Item item)
        {
            _paymentService.Pay(item.Price);
            _mangodb.Add(item);
        }
    }
}