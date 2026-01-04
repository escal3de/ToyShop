namespace ToyShop.Main
{
    public class Item
    {
        public string Name { get; set; }
        public decimal Price { get; set; }

        public Item(string itemName, decimal price)
        {
            Name = itemName;
            Price = price;
        }
    }
}