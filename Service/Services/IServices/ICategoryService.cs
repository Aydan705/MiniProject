using Domain.Entities;

namespace Service.Services.IServices
{
    public interface ICategoryService
    {
        void Create(Category category);
        void Update(int? id, Category category);
        void Delete(int? id);
        Category GetById(int? id);
        List<Category> GetAll();
        List<Category> SortCategoriesByName();
        List<Category> SearchCategoriesByName(string name);

        bool ExistsByName(string name);
        bool ExistsById(int? id);
    }
}
