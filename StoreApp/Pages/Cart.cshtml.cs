using Entities.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Contracts;




namespace StoreApp.Pages
{
    public class CartModel: PageModel
    {
        private readonly IServiceManager _manager;
        

        public Cart Cart{ get; set; } //IoC
        public CartModel(IServiceManager manager,Cart cartService)
        {
            _manager = manager;
            Cart=cartService ;
            
        }

        public string ReturnUrl { get; set; }="/";
        public void OnGet(string returnUrl)
        {
            ReturnUrl = returnUrl?? "/";
            Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
            
        }
        public IActionResult OnPost(int productId,string returnUrl)
        {
            Product product= _manager.ProductService.GetOneProduct(productId,false);
            if(product is not null)
            {
                //cart nesnesini sessiondan okuyoruz yoksa oluşturuyoruz
                //bunları yorum satırına alıyoruz çünkü contructurda cartservice ile bağlanıyoruz ve sessioncarta implemente oluyor.
                //Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
                //ekleme yapılıyor, artık class ve sessionda farklı bilgiler var.
                Cart.AddItem(product,1);
                //bu bilgile4ri sessiona yazıyoruz.
                //HttpContext.Session.SetJson("cart", Cart);

            }
            
            return Page();  //returnUrl
        
        }

        public IActionResult OnPostRemove(int id,string returnUrl)
        {
            //Cart = HttpContext.Session.GetJson<Cart>("cart") ?? new Cart();
            Cart.RemoveLine(Cart.Lines.First(cl=>cl.Product.ProductId.Equals(id)).Product);
            //HttpContext.Session.SetJson("cart", Cart);
            return Page();
        }

    }
}