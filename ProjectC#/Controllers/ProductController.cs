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
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter Product Name");
                    name = Console.ReadLine();
                    if(name is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Product name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Count(char.IsLetter) < 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Product name must contain at least 3 letters. Please try again.");
                        continue;
                    }
                    if (_categoryService.ExistsByName(name))
                    {
                        Console.WriteLine("A category with this name already exists. Please enter another product name.");
                        continue;
                    }
                    if (_productService.ExistsByName(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Product with this name already exists.");
                        continue;
                    }
                    break;
                }
                int count;
                while (true) {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter Product Count");
                    var countInput = Console.ReadLine();
                    if (countInput is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(countInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Count cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(countInput, out int countValue))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid count format. Please try again.");
                        continue;
                    }
                    if (countValue < 0 || (countValue == 0 && countInput.TrimStart().StartsWith('-')))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Count cannot be negative. Please try again.");
                        continue;
                    }
                    count = countValue;
                    break;
                }

                decimal price;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter Product Price");
                    var priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        return;
                    }
                    if(string.IsNullOrWhiteSpace(priceInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Price cannot be empty. Please try again.");
                        continue;
                    }
                    if (!decimal.TryParse(priceInput.Trim(),
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out price))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid price format. Use a decimal point, for example 12.50.");
                        continue;
                    }
                    if (price <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Price must be greater than zero. Please try again.");
                        continue;
                    }
                    break;
                }
                int categoryId;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter Category Id");
                    var categoryIdInput = Console.ReadLine();
                    if (categoryIdInput is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (string.IsNullOrWhiteSpace(categoryIdInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category ID cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(categoryIdInput, out categoryId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid category id format. Please try again.");
                        continue;
                    }
                    if (categoryId <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category ID must be a positive integer. Please try again.");
                        continue;
                    }
                    if (!_categoryService.ExistsById(categoryId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category with this ID does not exist. Please try again.");
                        continue;
                    }
                    break;
                }
                var category = _categoryService.GetById(categoryId);
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                _productService.Create(new Product { Name = name, Count = count, Price = price, CategoryId = categoryId, Category = category, CreatedTime = DateTime.Now });
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Product created successfully.");
                
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error creating product: {ex.Message}");
            }
        }
        public void Delete()
        {
            try
            {
                PrintProducts();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the product ID to delete (0 to go back): ", out int productId))
                {
                    return;
                }
                
                if(!_productService.ExistsById(productId))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Product with ID {productId} does not exist.");
                    return;
                }
                _productService.Delete(productId);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error deleting product: {ex.Message}");
            }
        }
        public void Update()
        {
            try
            {
                PrintProducts();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the product ID to update (0 to go back): ", out int productId))
                {
                    return;
                }
                if (!_productService.ExistsById(productId))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Product with ID {productId} does not exist.");
                    return;
                }
                var existingProduct = _productService.GetById(productId);
                string? name;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter new Product Name");
                    name = Console.ReadLine();
                    if (name is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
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
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Product name cannot be empty. Please try again.");
                        continue;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Count(char.IsLetter) < 3)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Product name must contain at least 3 letters. Please try again.");
                        continue;
                    }
                    if (_categoryService.ExistsByName(name))
                    {
                        Console.WriteLine("A category with this name already exists. Please enter another product name.");
                        continue;
                    }
                    if (_productService.ExistsByName(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("Product with this name already exists. Press Enter to keep the current name.");
                        continue;
                    }
                    break;
                }
                int count;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter new Product Count");
                    var countInput = Console.ReadLine();
                    if (countInput is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Input cannot be empty.");
                        return;
                    }
                    if (countInput.Length == 0)
                    {
                        count = existingProduct.Count;
                        break;
                    }
                    if (string.IsNullOrWhiteSpace(countInput))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Count cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(countInput, out int countValue))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid count format. Please try again.");
                        continue;
                    }
                    if (countValue < 0 || (countValue == 0 && countInput.TrimStart().StartsWith('-')))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Count cannot be negative. Please try again.");
                        continue;
                    }
                    count = countValue;
                    break;
                }
                decimal price;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter new Product Price");
                    var priceInput = Console.ReadLine();
                    if (priceInput is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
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
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Price cannot be empty. Please try again.");
                        continue;
                    }
                    if (!decimal.TryParse(priceInput.Trim(),
                        NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                        CultureInfo.InvariantCulture,
                        out price))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid price format. Use a decimal point, for example 12.50.");
                        continue;
                    }
                    if (price <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Price must be greater than zero. Please try again.");
                        continue;
                    }
                    break;
                }
                int categoryId;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter new Category Id");
                    var categoryIdInput = Console.ReadLine();
                    if (categoryIdInput is null)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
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
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category ID cannot be empty. Please try again.");
                        continue;
                    }
                    if (!int.TryParse(categoryIdInput, out categoryId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Invalid category id format. Please try again.");
                        continue;
                    }
                    if (categoryId <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category ID must be a positive integer. Please try again.");
                        continue;
                    }
                    if (!_categoryService.ExistsById(categoryId))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category with this ID does not exist. Please try again.");
                        continue;
                    }
                    break;
                }
                Category category = _categoryService.GetById(categoryId);
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                _productService.Update(productId, new Product { Name = name, Count = count, Price = price, CategoryId = categoryId, Category = category, CreatedTime = DateTime.Now });
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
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
                Console.ForegroundColor = ConsoleColor.Red;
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
                        return GetAll();
                    }
                    //if (string.IsNullOrWhiteSpace(name))
                    //{
                    //    Console.WriteLine("Product name cannot be empty. Please try again.");
                    //    continue;
                    //}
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
        private void PrintProducts()
        {
            var products = _productService.GetAll();

            Console.WriteLine("Available products : ");
            foreach (var product in products)
            {
                Console.WriteLine(
                    $"Id: {product.Id}, Name: {product.Name}, " +
                    $"Count: {product.Count}, Price: {product.Price}, " +
                    $"CategoryId: {product.CategoryId}" +
                    $"Created Time: {product.CreatedTime}");
            }
        }
    }
}
