using System.ComponentModel.DataAnnotations;

namespace AspCoreMvcWithEntityFramework2.Models
{
    public class Product
    {
        [Key]
        public int ProId { get; set; }
        public String ? ProName { get; set; }
        public int ProPrice { get; set; }
        public int ProQuantity { get; set; }
        public string ? ProImage { get; set; }
    }
}
