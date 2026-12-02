using Domain.Entities;

namespace Service.Services.IServices
{
    public interface IProductService
    {
        void Create(Product product);
        //void Update(int? id, Product product);
        void Delete(int? id);
        Product GetById(int? id);
        List<Product> GetAll();
    }
}
