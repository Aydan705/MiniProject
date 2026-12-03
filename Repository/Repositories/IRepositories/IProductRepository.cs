using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IProductRepository :IBaseRepository<Product>
    {
        List<Product> SearchProductsByName(string name);
        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
    }
}
