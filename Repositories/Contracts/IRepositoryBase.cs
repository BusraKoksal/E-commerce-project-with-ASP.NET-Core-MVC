using System.Linq.Expressions;

namespace Repositories.Contracts
{
    public interface IRepositoryBase<T>
    {
        IQueryable<T> FindAll(bool trackChanges);
        T? FindByCondition(Expression<Func<T, bool>> experession, bool trackChanges);
        void Create(T entity);
        void Remove(T entity);
        void Update(T entity);
    }
}