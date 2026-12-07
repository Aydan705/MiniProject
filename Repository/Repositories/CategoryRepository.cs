using Domain.Entities;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public Category SearchCategoriesByName(string name)
        {
            var data = GetAll().FirstOrDefault(x => x.Name.ToLower().Contains(name.ToLower()));
            return data;
        }

        public List<Category> SortCategoriesByName()
        {
            var data = GetAll().OrderBy(x => x.Name).ToList();
            return data;
        }
    }
}
