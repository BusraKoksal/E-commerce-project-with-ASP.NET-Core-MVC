using System.ComponentModel.DataAnnotations;

namespace Entities.Dtos
{
    public record ProductDto
    {
        //init olunca nesne değişmez garantisi
        public int ProductId { get; init; } //id isimli varsa otoamatik primary key algılanıyor,özel durumda yazılabilir.
        [Required(ErrorMessage = "ProductName is required")]
        public String? ProductName { get; init; } = String.Empty;
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; init; }
        public String Summary{ get; init; }= String.Empty;
        public String? ImageUrl{get; set; } 
        public int? CategoryId { get; init; } //Foreign key
        
    }
}