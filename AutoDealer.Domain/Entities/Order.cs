using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Domain.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public required string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public required string CustomerName { get; set; }
        public decimal Price { get; set; }
        public int CarId { get; set; }
        public required Car Car { get; set; }
    }
}
