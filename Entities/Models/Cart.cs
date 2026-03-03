namespace Entities.Models
{
    public class Cart
    {
       public List<CartLine> Lines {get;set;} 
       public Cart()
        {
            Lines = new List<CartLine>();
        }
        //AddItem tanımlımı biz mi ürettik başka isim olabilir miydi
        //firstordefault hazır mı ne işe yarıyor
        //quantitiy bu sayfada nasıl tanımlandı daha önce kullanılmadı çünkü
        public virtual void AddItem(Product product,int quantity)
        {
            CartLine? line=Lines.Where(l => l.Product.ProductId == product.ProductId).FirstOrDefault();
            if (line == null)
            {
                Lines.Add(new CartLine()
                {
                    Product = product,
                    Quantity = quantity
                });
            }
            else
            {
                line.Quantity += quantity;
            }
        }
        // removeline ve removeall metodunu biz mi üretiyoruz tanımlı mı? eşitlikte l.Prdouct diyoruz(büyük P ile) diğer tarafta ise product. diyoruz küçük p ile neden 
        public virtual void RemoveLine(Product product)=>  
            Lines.RemoveAll(l=> l.Product.ProductId == product.ProductId);
         //productprice ile miktar çarpımı dedik ama hangi quantity olduğunu nerden anlıyor, mesela bir üründen 4 diğerinden 3 tane alındı 
        public virtual decimal ComputeTotalValue()=>
            Lines.Sum(e=> e.Product.Price*e.Quantity);
        public virtual void Clear ()=>Lines.Clear();  
        //virtual anahtar sözcüğü bir sınıf devralındığında override, geçersiz saymak için kullanılır.  
    
    }
}