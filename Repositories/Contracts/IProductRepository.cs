using System.Net.Http.Headers;
using Entities.Models;

namespace Repositories.Contracts
{
    public interface IProductRepository : IRepositoryBase<Product>
    {
        IQueryable<Product> GetAllProducts(bool trackChanges);
        Product? GetOneProduct(int id, bool trackChanges);
        //interface ler uygulama detayları ile ilgiilenmezler bu sınıfların işidir. bu ifade burda olmazsa da çalışmaz.
        void CreateOneProduct(Product product);
        void DeleteOneProduct(Product product);
        void UpdateOneProduct(Product entity);
    }
    
}