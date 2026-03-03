using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Entities.Models;
public class Product
{
    public int ProductId { get; set; } //id isimli varsa otoamatik primary key algılanıyor,özel durumda yazılabilir.
    
    public String? ProductName { get; set; } = String.Empty;
    
    public decimal Price { get; set; }
    public String Summary{ get; set; }= String.Empty;
    public String? ImageUrl{get; set; } 
    public int? CategoryId { get; set; } //Foreign key
    public Category? Category{ get; set; } //navigation property
}
