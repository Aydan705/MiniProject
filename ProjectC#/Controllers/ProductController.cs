using Domain.Entities;
using Service.Services;
using Service.Services.IServices;

namespace ProjectC_.Controllers
{
    public class ProductController
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        public ProductController(ICategoryService categoryService, IProductService productService)
        {
            _productService = productService;
            _categoryService = categoryService;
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
                var category = _categoryService.GetById(categoryId);
                _productService.Create(new Product { Name = name, Price = price, CategoryId = categoryId, Category = category });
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
        public void Delete()
        {
            try
            {
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the product ID to delete (0 to go back): ", out int productId))
                {
                    return;
                }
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
        public void Update()
        {
            try
            {
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the product ID to update (0 to go back): ", out int productId))
                {
                    return;
                }
                Console.WriteLine("Please enter new Product Name");
                var name = Console.ReadLine();
                Console.WriteLine("Please enter new Product Price");
                var priceInput = Console.ReadLine();
                decimal price;
                if (!decimal.TryParse(priceInput, out price))
                {
                    throw new ArgumentException("Invalid price format.");
                }
                Console.WriteLine("Please enter new Category Id");
                var categoryIdInput = Console.ReadLine();
                int categoryId;
                if (!int.TryParse(categoryIdInput, out categoryId))
                {
                    throw new ArgumentException("Invalid category id format.");
                }
                _productService.Update(productId, new Product { Name = name, Price = price, CategoryId = categoryId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating product: {ex.Message}");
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
        public Product? GetById()
        {
            try
            {
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the product ID to get (0 to go back): ", out int productId))
                {
                    return null;
                }
                return _productService.GetById(productId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error retrieving product: {ex.Message}");
                return null;
            }
        }
        public List<Product> SearchProductsByName()
        {
            try
            {
                Console.WriteLine("Please enter the product name to search");
                string name = Console.ReadLine();
                return _productService.SearchProductsByName(name);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching products: {ex.Message}");
                return new List<Product>();
            }
        }
        public List<Product> FilterProductsByCategoryName()
        {
            try
            {
                Console.WriteLine("Please enter the category name to filter products");
                string categoryName = Console.ReadLine();
                return _productService.FilterProductsByCategoryName(categoryName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error filtering products: {ex.Message}");
                return new List<Product>();
            }
        }
        public List<Product> SortProductsByPrice()
        {
            try
            {
                return _productService.SortProductsByPrice();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sorting products: {ex.Message}");
                return new List<Product>();
            }
        }
    }
}
