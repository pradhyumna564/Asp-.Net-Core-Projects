namespace SportsStore.Core.Entities
{
    public class CustomerBasket
    {
        public CustomerBasket() { }                     // needed for JSON deserialization
        public CustomerBasket(string id) { Id = id; }

        public string Id { get; set; }
        public List<BasketItem> Items { get; set; } = new();
    }
}
