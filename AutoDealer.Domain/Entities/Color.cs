using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Domain.Entities
{
    public class Color
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
