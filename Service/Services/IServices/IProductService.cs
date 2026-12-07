using Domain.Entities;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void Create(Product product);
        void Update(int? id, Product product);
        void Delete(int? id);
        Product GetById(int? id);
        List<Product> GetAll();
        List<Product> SearchProductsByName(string name);
        List<Product> FilterProductsByCategoryName(string categoryName);
        List<Product> SortProductsByPrice();
        bool HasProductsInCategory(int categoryId);
        void DeleteProductsInCategory(int categoryId);
        bool ExistsById(int? id);
        bool ExistsByName(string name);
    }
}
