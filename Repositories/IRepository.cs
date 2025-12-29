using Super_Market.Models;

namespace Super_Market.Repositories
{
    public interface IRepository<T>
    {
        Task Add(T entity);
        public void Update(T entity);
        public void Delete(T entity);
        Task <T?> GetById(int id);
        Task <List<T>> GetAll();
        Task<List<T>> GetWhere(Func<T, bool> predicate);
        Task Save();
    }
}
