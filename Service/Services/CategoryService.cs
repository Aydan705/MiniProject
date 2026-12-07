using Domain.Entities;
using Repository.Repositories;
using Repository.Repositories.IRepositories;
using Service.Helpers.Exceptions;
using Service.Services.IServices;

namespace Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService()
        {
            _categoryRepository = new CategoryRepository();
        }
        public void Create(Category category)
        {
            _categoryRepository.Create(category);
        }

        public void Delete(int? id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "CategoryId has not been entered.");
            }
            var data = _categoryRepository.GetById(id.Value);
            if (data == null) 
            { 
                throw new NotFoundException($"Category with Id {id.Value} not found.");
            }
            else
            {
                _categoryRepository.Delete(data);
            }
        }

        public List<Category> GetAll()
        {
            if (_categoryRepository.GetAll().Count == 0)
            {
                throw new NotFoundException("No categories found.");
            }
            return _categoryRepository.GetAll();
        }

        public Category GetById(int? id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "CategoryId has not been entered.");
            }
            var data = _categoryRepository.GetById(id.Value);
            if (data == null)
            {
                throw new NotFoundException($"Category with Id {id.Value} not found.");
            }
            return data;
        }

        public List<Category> SearchCategoriesByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentNullException(nameof(name), "Category name has not been entered.");
            }
            var data = _categoryRepository.SearchCategoriesByName(name);
            if (data.Count == 0)
            {
                throw new NotFoundException($"Category with name {name} not found.");
            }
            return data;
        }

        public List<Category> SortCategoriesByName()
        {
            if (_categoryRepository.GetAll().Count == 0)
            {
                throw new NotFoundException("No categories found.");
            }
            return _categoryRepository.SortCategoriesByName();
        }

        public void Update(int? id, Category category)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "CategoryId has not been entered.");
            }
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Category has not been entered.");
            }
            var existingCategory = _categoryRepository.GetById(id.Value);
            if (existingCategory == null)
            {
                throw new NotFoundException($"Category with Id {id.Value} not found.");
            }

            else
            {
                existingCategory.Name = category.Name;
                _categoryRepository.Update(existingCategory);
            }
        }
        public bool ExistsByName(string name)
        {
            return _categoryRepository.GetAll().Any(category =>
                string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase));
        }
        public bool ExistsById(int? id)
        {
            if (id == null)
            {
                throw new ArgumentNullException(nameof(id), "CategoryId has not been entered.");
            }
            return _categoryRepository.GetAll().Any(category => category.Id == id.Value);
        }
    }   
}
