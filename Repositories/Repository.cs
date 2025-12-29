using Microsoft.EntityFrameworkCore;
using Super_Market.Models;

namespace Super_Market.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        Super_Market_Context Super_Market_Context;
        private readonly DbSet<T> dbSet;

        public Repository(Super_Market_Context _Super_Market_Context)
        {
            Super_Market_Context = _Super_Market_Context;
            dbSet = Super_Market_Context.Set<T>();

        }
        public async Task Add(T entity)
        {
            await dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public async Task<T?> GetById(int id)
        {
            return await dbSet.FindAsync(id);
        }
        public async Task<List<T>> GetAll()
        {
            return await dbSet.ToListAsync();
        }
        public async Task<List<T>> GetWhere(Func<T, bool> predicate)
        {
            return await Task.FromResult(dbSet.Where(predicate).ToList());
        }

        public async Task Save()
        {
            await Super_Market_Context.SaveChangesAsync();
        }
    }
}
