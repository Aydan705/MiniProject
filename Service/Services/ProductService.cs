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
            if (_productRepository.GetAll().Count == 0)
            {
                throw new NotFoundException("No products found.");
            }
            return _productRepository.GetAll();
        }
        public void Update(int? id, Product product)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "ProductId has not been entered.");
            }
            if(product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product object cannot be null.");
            }
            var existingProduct = _productRepository.GetById(id.Value);
            if (existingProduct == null)
            {
                throw new NotFoundException($"Product with Id {id.Value} not found.");
            }
            else
            {
                existingProduct.Name = product.Name;
                existingProduct.Count = product.Count;
                existingProduct.Price = product.Price;
                existingProduct.CategoryId = product.CategoryId;
                existingProduct.Category = product.Category;
                _productRepository.Update(existingProduct);
            }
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

        public List<Product> SearchProductsByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Product name cannot be null or empty.", nameof(name));
            }
            //else if (name.Length < 3)
            //{
            //    throw new ArgumentException("Product name must be at least 3 characters long.", nameof(name));
            //}
            var products = _productRepository.SearchProductsByName(name);
            if (products == null || products.Count == 0)
            {
                throw new NotFoundException($"No products found with the name '{name}'.");
            }
            return products;
        }
        public List<Product> FilterProductsByCategoryName(string categoryName)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
            {
                throw new ArgumentException("Category name cannot be null or empty.", nameof(categoryName));
            }
            else if (categoryName.Length < 2)
            {
                throw new ArgumentException("Category name must be at least 2 characters long.", nameof(categoryName));
            }
            var products = _productRepository.FilterProductsByCategoryName(categoryName);
            if (products == null || products.Count == 0)
            {
                throw new NotFoundException($"No products found for the category '{categoryName}'.");
            }
            return products;
        }

        public List<Product> SortProductsByPrice()
        {
            var products = _productRepository.SortProductsByPrice();
            if (products == null || products.Count == 0)
            {
                throw new NotFoundException("No products found to sort by price.");
            }
            return products;
        }
        public bool HasProductsInCategory(int categoryId)
        {
            var products = _productRepository.GetAll();
            return products.Any(p => p.CategoryId == categoryId);
        }
        public void DeleteProductsInCategory(int categoryId)
        {
            var products = _productRepository.GetAll();
            var productsInCategory = products.Where(p => p.CategoryId == categoryId).ToList();
            if (productsInCategory.Count == 0)
            {
                throw new NotFoundException($"No products found in category with Id {categoryId}.");
            }
            foreach (var product in productsInCategory)
            {
                _productRepository.Delete(product);
            }
        }
        public bool ExistsById(int? id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "ProductId has not been entered.");
            }
            return _productRepository.GetAll().Any(product => product.Id == id.Value);
        }
        public bool ExistsByName(string name)
        {
            return _productRepository.GetAll().Any(product =>
                string.Equals(product.Name, name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
