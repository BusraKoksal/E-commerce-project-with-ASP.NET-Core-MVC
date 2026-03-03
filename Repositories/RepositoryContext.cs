using System.Reflection;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Repositories
{
    public class RepositoryContext : DbContext
    {
        private DbContextOptionsBuilder dbContextOptionsBuilder;

        public DbSet<Product>Products { get; set; }
        public DbSet<Category>Categories { get; set; }
//Product ta bulunan 3 adet alanı(isim id fiyat) tutan ve tabloya yansıtmakla görevli Products çoğul olarak oluşturuluyor. 
        public RepositoryContext(DbContextOptions<RepositoryContext> options)
        : base(options)
        {

        }

        public RepositoryContext(DbContextOptionsBuilder dbContextOptionsBuilder)
        {
            this.dbContextOptionsBuilder = dbContextOptionsBuilder;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);// sor

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
                



            

           
            
        }

    }
}
