namespace Domain.Entities
{
    public sealed class Category: BaseEntity
    {
        public string Name{ get; set; }

        public List<Product> Products { get; set; }
    }
}
