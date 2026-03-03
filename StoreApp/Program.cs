using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repositories;
using Repositories.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Services.Contracts;
using Services;
using Entities.Models;
using Microsoft.Extensions.Options;
using StoreApp.Models;





var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<RepositoryContext>(options=>{
    options.UseSqlite(builder.Configuration.GetConnectionString("Sqlconnection"), b => b.MigrationsAssembly("StoreApp"));
}); 

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
    {
    options.Cookie.Name = "StoreApp.Session";
    options.IdleTimeout=TimeSpan.FromSeconds(10);
    }
);
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


//IRepositoryManagere karşılık RepositoryManageri kullanacığımı yazıyorum IoC(kayıt işlemi için)
builder.Services.AddScoped<IRepositoryManager,RepositoryManager>();
builder.Services.AddScoped<IProductRepository,ProductRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

builder.Services.AddScoped<IServiceManager, ServiceManager>();
builder.Services.AddScoped<IProductService, ProductManager>();
builder.Services.AddScoped<ICategoryService, CategoryManager>();
builder.Services.AddScoped<Cart>(c => SessionCart.GetCart(c));
builder.Services.AddAutoMapper(typeof(Program));


var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
app.UseHttpsRedirection();
app.UseSession();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);
app.MapRazorPages();



app.Run();
