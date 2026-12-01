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
    }
}
