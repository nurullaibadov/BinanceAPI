using BinanceTradingApp.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace BinanceTradingApp.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public async Task UpdateAsync(T entity) { _dbSet.Update(entity); await Task.CompletedTask; }
        public async Task DeleteAsync(T entity) { _dbSet.Remove(entity); await Task.CompletedTask; }
        public async Task<List<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public Task<T> GetByIdAsync(int id) => _dbSet.FindAsync(id).AsTask();
        public async Task<List<T>> GetAsync(Expression<Func<T, bool>> filter) => await _dbSet.Where(filter).ToListAsync();
    }
}
