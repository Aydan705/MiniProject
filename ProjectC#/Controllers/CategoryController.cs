using Domain.Entities;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace ProjectC_.Controllers
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        public CategoryController(ICategoryService categoryService, IProductService productService)
        {
            _categoryService = categoryService;
            _productService = productService;
        }

        public void Create()
        {
            try
            {
                string? name;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("Please enter Category Name: ");
                    name = Console.ReadLine();

                    if (name is null)
                    {
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category name cannot be empty.");
                        continue;
                    }
                    //name = string.Join(" ", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    if (name.Any(char.IsDigit))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category name cannot contain numbers.");
                        continue;
                    }
                    if (name.Count(char.IsLetter) < 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category name must contain at least 2 letters.");
                        continue;
                    }
                    if (_productService.ExistsByName(name))
                    {
                        Console.WriteLine("A product with this name already exists. Please enter another category name.");
                        continue;
                    }
                    if (_categoryService.ExistsByName(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category with this name already exists.");
                        continue;
                    }
                    break;
                }

                _categoryService.Create(new Category { Name = name, CreatedTime = DateTime.Now });
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Category created successfully.");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error creating category: {ex.Message}");
            }
        }
        public void Delete()
        {
            try
            {
                PrintCategories();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the category ID to delete (0 to go back): ", out int categoryId))
                {
                    return;
                }
                _categoryService.GetById(categoryId);
                if (_productService.HasProductsInCategory(categoryId))
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("This category has products.");
                    Console.WriteLine("1. Delete the category and all its products");
                    Console.WriteLine("0. Cancel");

                    while (true)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.Write("Please select an option: ");
                        var choice = Console.ReadLine()?.Trim();

                        if (choice is null || choice == "0")
                        {
                            return;
                        }

                        if (choice == "1")
                        {
                            break;
                        }
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("Please enter 0 or 1.");
                    }
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Category and its products deleted successfully.");
                    _productService.DeleteProductsInCategory(categoryId);
                    Console.WriteLine("");
                }

                _categoryService.Delete(categoryId);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Category deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
            }
        }
        public Category? GetById()
        {
            try
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the category ID to get (0 to go back): ", out int categoryId))
                {
                    
                    return null;
                }
                return _categoryService.GetById(categoryId);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error retrieving category: {ex.Message}");
                return null;
            }
        }

        public List<Category> GetAll()
        {
            try
            {
                return _categoryService.GetAll();
            }
            catch (NotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                return new List<Category>();
            }
        }
        public void Update()
        {
            try
            {
                PrintCategories();
                Console.ForegroundColor = ConsoleColor.Yellow;
                if (!ConsoleInputHelper.TryReadPositiveIdOrCancel("Enter the category ID to update: ", out int categoryId))
                {
                    return;
                }

                var existingCategory = _categoryService.GetById(categoryId);
                string? name;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.WriteLine("Please enter the new name for the category");
                    name = Console.ReadLine();

                    if (name is null)
                    {
                        return;
                    }
                    if (name.Length == 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("No changes made.");
                        return;
                    }
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));

                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category name cannot be empty.");
                        continue;
                    }
                    //name = string.Join(" ", name.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                    if (name.Count(char.IsLetter) < 2)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Category name must contain at least 2 letters.");
                        continue;
                    }
                    if (_productService.ExistsByName(name))
                    {
                        Console.WriteLine("A product with this name already exists. Please enter another category name.");
                        continue;
                    }
                    if (_categoryService.ExistsByName(name))
                    {
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine(
                            "Category with this name already exists. " +
                            "Press Enter to keep the current name.");
                        continue;
                    }
                    break;
                }

                Category category = new Category { Name = name };
                _categoryService.Update(categoryId, category);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error updating category: {ex.Message}");
            }
        }
        public List<Category> SearchCategoriesByName()
        {
            try
            {
                var count = _categoryService.GetAll().Any();
                if (!count)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("No categories found.");
                    return new List<Category>();
                }
                string? name;
                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.DarkYellow;
                    Console.Write("Please enter the category name to search for:");
                    name = Console.ReadLine();

                    if (name is null)
                    {
                        return null;
                    }
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        return GetAll();
                    }
                    //if (string.IsNullOrWhiteSpace(name))
                    //{
                    //    Console.WriteLine("Category name cannot be empty.");
                    //    continue;
                    //}
                    name = string.Join(" ", name.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries));
                    break;
                }
                return _categoryService.SearchCategoriesByName(name);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error searching category: {ex.Message}");
                return new List<Category>();
            }
        }
        public List<Category> SortCategoriesByName()
        {
            try
            {
                return _categoryService.SortCategoriesByName();
            }
            catch (NotFoundException ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
                return new List<Category>();
            }
        }
        public void PrintCategories()
        {
            var categories = GetAll();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Available categories : ");
            Console.WriteLine("Categories:");
            foreach (var category in categories)
            {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine($"ID: {category.Id}, Name: {category.Name}, Created Time: {category.CreatedTime}  ");
            }
        }
    }
}
