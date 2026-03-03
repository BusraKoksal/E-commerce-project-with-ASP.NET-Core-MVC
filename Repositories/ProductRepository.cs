using Entities.Models;
using Repositories.Contracts;
using SQLitePCL;

namespace Repositories

{
    public class ProductRepository : RepositoryBase<Product>, IProductRepository
    {
        public ProductRepository(RepositoryContext context) : base(context)
        {
        }

        public void CreateOneProduct(Product product) => Create(product);

        public IQueryable<Product> GetAllProducts(bool trackChanges) => FindAll(trackChanges);

        //interface
        public Product? GetOneProduct(int id, bool trackChanges)
        {
            return FindByCondition(p => p.ProductId.Equals(id), trackChanges);
        }
        
        public void DeleteOneProduct(Product product) => Remove(product);

        public void UpdateOneProduct(Product entity)=>Update(entity);
      
    }
}