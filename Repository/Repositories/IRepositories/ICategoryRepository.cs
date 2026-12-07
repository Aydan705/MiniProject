using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        List<Category> SortCategoriesByName();
        List<Category> SearchCategoriesByName(string name);
    }
}
