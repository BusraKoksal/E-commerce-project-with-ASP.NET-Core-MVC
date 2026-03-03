using Entities.Models;
using StoreApp.Infastructe;

namespace StoreApp.Models
{
    //SESSİONCART BİR CART CLASS NESNESİDİR.
    public class SessionCart : Cart
    {
        public ISession? Session { get; set; }
        // ısession üretmemiz gerekiyor ki oturum için sessionlara erişebilelim.
        public static Cart GetCart(IServiceProvider services)
        //getcart ile özel cart bilgilerini getirmek için servis katmanlarından erişiyoruz 
        {
            ISession? session=services.GetRequiredService<IHttpContextAccessor>().HttpContext?.Session;
            SessionCart cart=session?.GetJson<SessionCart>("cart") ?? new SessionCart();
            //elimizde cart bilgisi var şimdi session prapıyla bağlayalım.
            cart.Session = session;
            return cart;
        }
        public override void AddItem(Product product, int quantity)
        {
            base.AddItem(product, quantity);
            Session?.SetJson<SessionCart>("cart", this);
        }
        public override void Clear()
        {
            base.Clear();
            Session?.Remove("cart");
        }
        public override void RemoveLine(Product product)
        {
            base.RemoveLine(product);
            Session?.SetJson<SessionCart>("cart",this);
        }
    }
}