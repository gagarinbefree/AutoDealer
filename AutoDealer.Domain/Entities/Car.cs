using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Domain.Entities
{
    public class Car
    {
        public int Id { get; set; }
        public int ModelId { get; set; }
        public int ColorId { get; set; }
        public int TrimId { get; set; }
        public required Model Model { get; set; }
        public required Color Color { get; set; }
        public required Trim Trim { get; set; }
        public ICollection<Order> SalesOrders { get; set; } = new List<Order>();
    }
}
