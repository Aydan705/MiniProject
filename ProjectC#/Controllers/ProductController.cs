using Domain.Entities;
using Service.Services;
using Service.Services.IServices;

namespace ProjectC_.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;
        public ProductController()
        {
            _productService = new ProductService();
        }
        public void Create()
        {
            try
            {
                Console.WriteLine("Please enter Product Name");
                var name = Console.ReadLine();
                Console.WriteLine("Please enter Product Price");
                var priceInput = Console.ReadLine();
                decimal price;
                if (!decimal.TryParse(priceInput, out price))
                {
                    throw new ArgumentException("Invalid price format.");
                }
                Console.WriteLine("Please enter Category Id");
                var categoryIdInput = Console.ReadLine();
                int categoryId;
                if (!int.TryParse(categoryIdInput, out categoryId))
                {
                    throw new ArgumentException("Invalid category id format.");
                }
                _productService.Create(new Product { Name = name, Price = price, CategoryId = categoryId });
                Console.WriteLine("Product created successfully.");
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Error creating product: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error creating product: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating product: {ex.Message}");
            }
        }
        public void Delete(int? id)
        {
            try
            {
                Console.WriteLine("Please enter the id you want to delete");
                int productId = int.Parse(Console.ReadLine());
                _productService.Delete(productId);
            }
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Error deleting product: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting product: {ex.Message}");
            }
        }
        public List<Product> GetAll()
        {
            try
            {
                return _productService.GetAll();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving products: {ex.Message}");
                return new List<Product>();
            }
        }
    }
}
