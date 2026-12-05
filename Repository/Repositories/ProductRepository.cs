using Domain.Entities;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            // Filter products by category name (case-insensitive)
            var data = GetAll().Where(x => x.Category.Name.Equals(categoryName, StringComparison.OrdinalIgnoreCase)).ToList();
            return data;
        }

        public List<Product> SearchProductsByName(string name)
        {
            var data = GetAll().Where(x => x.Name.ToLower().Contains(name.ToLower())).ToList();
            return data;
        }

        public List<Product> SortProductsByPrice()
        {
            var data = GetAll().OrderBy(x => x.Price).ToList();
            return data;
        }
    }
}
