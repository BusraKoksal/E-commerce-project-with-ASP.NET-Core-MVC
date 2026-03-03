namespace Services.Contracts
{
    public interface IServiceManager
    {
        //iki tane servisim var:(yetkilendirme-order service gibi tanımlamalar yapılabilir.)
        IProductService ProductService { get; }
        ICategoryService CategoryService{ get; }
    }
}
 