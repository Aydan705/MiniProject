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
            catch (ArgumentNullException ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating category: {ex.Message}");
            }
        }
        public void Delete(int? id)
        {
            try
            {
                Console.WriteLine("Please enter the id you want to delete");
                int categoryId = int.Parse(Console.ReadLine());
                _categoryService.Delete(categoryId);
            }
            catch(ArgumentNullException ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting category: {ex.Message}");
            }
        }
        //public Category GetById(int id)
        //{
        //    return _categoryService.GetById(id);
        //}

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
    }
}
