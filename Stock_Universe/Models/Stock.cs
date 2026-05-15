using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace Stock_Universe.Models
{
    public class Stock
    {
        public int Id { get; set; }
        
        [Required]
        public string Symbol { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentPrice { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal DayHigh { get; set; }
        [Column(TypeName = "decimal(18,2)")]
        public decimal DayLow { get; set; }
        public long Volume { get; set; }
        public string Sector { get; set; }

    }
}
