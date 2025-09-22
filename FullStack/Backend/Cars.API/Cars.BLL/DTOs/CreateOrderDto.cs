using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.BLL.DTOs
{
    public class CreateOrderDto
    {
        public int CarId { get; set; }
        public string BuyerName { get; set; } = null!;
        public string BuyerPhone { get; set; } = null!;
    }
}
