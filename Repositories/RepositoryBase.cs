using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Repositories.Contracts;

namespace Repositories
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T>
    where T : class, new()
    {
        protected readonly RepositoryContext _context;

        protected RepositoryBase(RepositoryContext context)
        {
            _context = context;
        }

        public void Create(T entity)
        {
            _context.Set<T>().Add(entity);
        }

        public IQueryable<T> FindAll(bool trackChanges)
        {
            return trackChanges
            ? _context.Set<T>()
            : _context.Set<T>().AsNoTracking();
        }

        public T? FindByCondition(Expression<Func<T, bool>> experession, bool trackChanges)
        {
            return trackChanges
            ? _context.Set<T>().Where(experession).SingleOrDefault()
            : _context.Set<T>().Where(experession).AsNoTracking().SingleOrDefault();
        }
        public void Remove(T entity)
        {
            _context.Set<T>().Remove(entity);
            
        }

        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
    }
}