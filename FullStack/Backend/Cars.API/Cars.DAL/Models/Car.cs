using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cars.DAL.Models
{
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }     
        public int Year { get; set; }          
        public decimal Price { get; set; }    
        public string Color { get; set; }
        public int Quantity { get; set; }
        public string ImageUrl { get; set; }


        public bool IsAvailable { get; set; }

        public int BrandId { get; set; }
        public Brand Brand { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}
