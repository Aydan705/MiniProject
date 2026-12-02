using Domain.Entities;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService()
        {
            _productRepository = new ProductRepository();
        }
        public void Create(Product product)
        {
            _productRepository.Create(product);
        }

        public void Delete(int? id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "ProductId has not been entered.");
            }
            var data = _productRepository.GetById(id.Value);
            if (data == null)
            {
                throw new NotFoundException($"Product with Id {id.Value} not found.");
            }
            else
            {
                _productRepository.Delete(data);
            }
        }

        public List<Product> GetAll()
        {
            return _productRepository.GetAll();
        }

        public Product GetById(int? id)
        {
            if(id == null)
            {
                throw new ArgumentNullException(nameof(id), "ProductId has not been entered.");
            }
            var data = _productRepository.GetById(id.Value);
            if (data == null)
            {
                throw new NotFoundException($"Product with Id {id.Value} not found.");
            }
            return data;
        }
    }
}
