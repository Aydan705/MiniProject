using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        List<Category> SortCategoriesByName();
        Category SearchCategoriesByName(string name);
    }
}
