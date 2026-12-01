using Domain.Entities;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class ProductRepository :BaseRepository<Product>, IProductRepository
    {
    }
}
