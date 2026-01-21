
using Microsoft.EntityFrameworkCore;
using World.API.Data;

namespace World.API.Repository.IRepository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _dbContext;

        public GenericRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Create(T entity)
        {
            await _dbContext.AddAsync(entity);
            await Save();
        }

        public Task Delete(T entity)
        {
            _dbContext.Remove(entity);
            return Save();
        }

        public async Task<T> Get(int id)
        {
           return await _dbContext.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> GetAll()
        {
            return await _dbContext.Set<T>().ToListAsync();
        }

        public bool IsRecordExists(System.Linq.Expressions.Expression<Func<T, bool>> expression)
        {
            var result = _dbContext.Set<T>().AsQueryable().Where(expression).Any();
            return result;
        }

        public async Task Save()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
