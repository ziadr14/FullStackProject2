using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.BLL.DTOs
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public string CarModel { get; set; } = null!;
        public decimal CarPrice { get; set; }
        public string BuyerName { get; set; } = null!;
        public string BuyerPhone { get; set; } = null!;
        public DateTime OrderDate { get; set; }
        public string imgUrl { get; set; }
    }
}
