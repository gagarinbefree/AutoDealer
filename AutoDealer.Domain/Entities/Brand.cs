using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDealer.Domain.Entities
{
    public class Brand
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public ICollection<Model> Models { get; set; } = new List<Model>();
    }
}
