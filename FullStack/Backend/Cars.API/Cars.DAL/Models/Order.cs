using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.DAL.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }   
        public int Quantity { get; set; }       
        public decimal TotalPrice { get; set; }
        public string BuyerName { get; set; }      
        public string BuyerPhone { get; set; }
        public int CarId { get; set; }
        public Car Car { get; set; }

    }
}
