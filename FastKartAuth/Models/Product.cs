namespace FastKartAuth.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public ICollection<BasketItem> BasketItems { get; set; }
    }
}
