using Domain.Entities;
using Service.Services;
using Service.Services.IServices;
using System.Globalization;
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
                string? name;
                while (true)
                {
                    Console.WriteLine("Please enter Product Name");
                    name = Console.ReadLine();
                    if(name is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Product name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Count(char.IsLetter) < 3)
                    {
                        Console.WriteLine("Product name must contain at least 3 letters. Please try again.");
                        continue;
                    }
                    break;
                }
                decimal price;
                while (true)
                {
                    Console.WriteLine("Please enter Product Price");
                    var priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        return;
                    }
                    if(string.IsNullOrWhiteSpace(priceInput))
                    {
                        Console.WriteLine("Price cannot be empty. Please try again.");
                        continue;
                    }
                    if (!decimal.TryParse(priceInput.Trim(),
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out price))
                    {
                        Console.WriteLine("Invalid price format. Use a decimal point, for example 12.50.");
                        continue;
                    }
                    if (price <= 0)
                    {
                        Console.WriteLine("Price must be greater than zero. Please try again.");
                        continue;
                    }
                    break;
                }
                int categoryId;
                while (true)
                {
                    Console.WriteLine("Please enter Category Id");
                    var categoryIdInput = Console.ReadLine();
                    if (categoryIdInput is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(categoryIdInput))
                    {
                        Console.WriteLine("Category ID cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(categoryIdInput, out categoryId))
                    {
                        Console.WriteLine("Invalid category id format. Please try again.");
                        continue;
                    }
                    if (categoryId <= 0)
                    {
                        Console.WriteLine("Category ID must be a positive integer. Please try again.");
                        continue;
                    }
                    if (!_categoryService.ExistsById(categoryId))
                    {
                        Console.WriteLine("Category with this ID does not exist. Please try again.");
                        continue;
                    }
                    break;
                }
                var category = _categoryService.GetById(categoryId);
                _productService.Create(new Product { Name = name, Price = price, CategoryId = categoryId, Category = category });
                Console.WriteLine("Product created successfully.");
                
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
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the product ID to delete (0 to go back): ", out int productId))
                {
                    return;
                }
                
                if(!_productService.ExistsById(productId))
                {
                    Console.WriteLine($"Product with ID {productId} does not exist.");
                    return;
                }
                _productService.Delete(productId);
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
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the product ID to update (0 to go back): ", out int productId))
                {
                    return;
                }
                if (!_productService.ExistsById(productId))
                {
                    Console.WriteLine($"Product with ID {productId} does not exist.");
                    return;
                }
                var existingProduct = _productService.GetById(productId);
                string? name;
                while (true)
                {
                    Console.WriteLine("Please enter new Product Name");
                    name = Console.ReadLine();
                    if (name is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (name.Length == 0) 
                    { 
                        name = existingProduct.Name;
                        break;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Product name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Count(char.IsLetter) < 3)
                    {
                        Console.WriteLine("Product name must contain at least 3 letters. Please try again.");
                        continue;
                    }
                    break;
                }
                decimal price;
                while (true)
                {
                    Console.WriteLine("Please enter new Product Price");
                    var priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (priceInput.Length == 0) 
                    { 
                        price = existingProduct.Price; 
                        break;
                    }
                    if (string.IsNullOrWhiteSpace(priceInput))
                    {
                        Console.WriteLine("Price cannot be empty. Please try again.");
                        continue;
                    }
                    if (!decimal.TryParse(priceInput.Trim(),
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out price))
                    {
                        Console.WriteLine("Invalid price format. Use a decimal point, for example 12.50.");
                        continue;
                    }
                    if (price <= 0)
                    {
                        Console.WriteLine("Price must be greater than zero. Please try again.");
                        continue;
                    }
                    break;
                }
                int categoryId;
                while (true)
                {
                    Console.WriteLine("Please enter new Category Id");
                    var categoryIdInput = Console.ReadLine();
                    if (categoryIdInput is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (categoryIdInput.Length == 0) 
                    { 
                        categoryId = existingProduct.CategoryId; 
                        break;
                    }
                    if (string.IsNullOrWhiteSpace(categoryIdInput))
                    {
                        Console.WriteLine("Category ID cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(categoryIdInput, out categoryId))
                    {
                        Console.WriteLine("Invalid category id format. Please try again.");
                        continue;
                    }
                    if (categoryId <= 0)
                    {
                        Console.WriteLine("Category ID must be a positive integer. Please try again.");
                        continue;
                    }
                    if (!_categoryService.ExistsById(categoryId))
                    {
                        Console.WriteLine("Category with this ID does not exist. Please try again.");
                        continue;
                    }
                    break;
                }
                Category category = _categoryService.GetById(categoryId);
                _productService.Update(productId, new Product { Name = name, Price = price, CategoryId = categoryId, Category = category });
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
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the product ID to get (0 to go back): ", out int productId))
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
                //Console.WriteLine("Please enter the product name to search");
                //string name = Console.ReadLine();
                string? name;
                while (true)
                {
                    Console.WriteLine("Please enter the product name to search");
                    name = Console.ReadLine();
                    if (name is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return new List<Product>();
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Product name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    
                    break;
                }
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
                //Console.WriteLine("Please enter the category name to filter products");
                //string categoryName = Console.ReadLine();
                string? categoryName;
                while (true)
                {
                    Console.WriteLine("Please enter the category name to filter products");
                    categoryName = Console.ReadLine();
                    if (categoryName is null)
                    {
                        Console.WriteLine("Input cannot be empty.");
                        return new List<Product>();
                    }
                    if (string.IsNullOrWhiteSpace(categoryName))
                    {
                        Console.WriteLine("Category name cannot be empty. Please try again.");
                        continue;
                    }
                    categoryName = string.Join(" ", categoryName.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    
                    break;
                }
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
