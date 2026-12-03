using Domain.Entities;
using Service.Services;
using Service.Services.IServices;

namespace ProjectC_.Controllers
{
    public class CategoryController
    {
        private readonly ICategoryService _categoryService;
        public CategoryController()
        {
            _categoryService = new CategoryService();
        }

        public void Create()
        {
            try
            {
                Console.WriteLine("Please enter Category Name");

                var name = Console.ReadLine();

                _categoryService.Create(new Category { Name = name});

                Console.WriteLine("Category created successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
            }
        }
        public void Delete()
        {
            try
            {
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the category ID to delete (0 to go back): ", out int categoryId))
                {
                    return;
                }
                _categoryService.Delete(categoryId);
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
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the category ID to get (0 to go back): ", out int categoryId))
                {
                    return null;
                }
                return _categoryService.GetById(categoryId);
            }
            catch (Exception ex)
            {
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
            catch(Exception ex)
            {
                Console.WriteLine($"Error retrieving categories: {ex.Message}");
                return new List<Category>();
            }
        }
        public void Update()
        {
            try
            {
                if (!ConsoleInputHelper.TryReadPositiveId("Enter the category ID to update: ", out int categoryId))
                {
                    return;
                }
                Console.WriteLine("Please enter the new name for the category");
                var name = Console.ReadLine();
                Category category = new Category { Name = name };
                _categoryService.Update(categoryId, category);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating category: {ex.Message}");
            }
        }
        public Category? SearchCategoriesByName()
        {
            try
            {
                Console.WriteLine("Please enter the category name to search for:");
                var name = Console.ReadLine();
                return _categoryService.SearchCategoriesByName(name);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error searching category: {ex.Message}");
                return null;
            }
        }
        public List<Category> SortCategoriesByName()
        {
            try
            {
                return _categoryService.SortCategoriesByName();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sorting categories: {ex.Message}");
                return new List<Category>();
            }
        }
        //private static bool TryReadPositiveId(string prompt, out int id)
        //{
        //    Console.Write(prompt);

        //    if (int.TryParse(Console.ReadLine(), out id) && id > 0)
        //    {
        //        return true;
        //    }

        //    Console.WriteLine("Please enter a positive whole number.");
        //    return false;
        //}
    }
}
