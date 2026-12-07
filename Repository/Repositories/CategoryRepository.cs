using Domain.Entities;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public List<Category> SearchCategoriesByName(string name)
        {
            var data = GetAll().Where(x => x.Name.ToLower().Contains(name.ToLower())).ToList();
            return data;
        }

        public List<Category> SortCategoriesByName()
        {
            var data = GetAll().OrderBy(x => x.Name).ToList();
            return data;
        }
    }
}
