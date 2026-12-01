using Domain.Entities;

namespace Repository.Data
{
    public class AppDBContext<T> where T : BaseEntity
    {
        public List<T> _datas;
        public AppDBContext()
        {
            _datas = new List<T>();
        }
    }
}
