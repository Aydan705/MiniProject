using Domain.Entities;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDBContext<T> _context;
        public int count = 0;

        public BaseRepository()
        {
            _context = new AppDBContext<T>();
        }
        public void Create(T entity)
        {
            if (entity is null) throw new ArgumentNullException();
            entity.Id = ++count;
            _context._datas.Add(entity);
        }

        public void Delete(T entity)
        {
            var data = _context._datas.FirstOrDefault(x => x.Id == entity.Id);
            _context ._datas.Remove(data);
        }

        public List<T> GetAll()
        {
            return _context._datas.ToList();
        }

        public T GetById(int id)
        {
            var data = _context._datas.FirstOrDefault(x => x.Id == id);
            return data;
        }

        public void Update(T entity)
        {
            var data = _context._datas.FirstOrDefault(x => x.Id == entity.Id);
            if (data != null)
            {
                int index = _context._datas.IndexOf(data);
                _context._datas[index] = entity;
            }
        }
    }
}
