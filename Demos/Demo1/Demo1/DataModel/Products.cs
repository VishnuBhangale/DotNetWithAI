using System.ComponentModel.DataAnnotations;

namespace Demo1.DBContext
{
    public class Products
    {
        [Key]
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductMFG { get; set; }
    }
}
