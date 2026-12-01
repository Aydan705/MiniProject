using Domain.Entities;

namespace Repository.Repositories.IRepositories
{
    public interface IBaseRepository<T> where T : BaseEntity
    {
        List<T> GetAll();
        T GetById(int id);
        void Create(T entity);
        //void Update(T entity);
        void Delete(T entity);
    }
}
