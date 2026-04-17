using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatiBul.Entity.Entities
{
    public class Dog
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Breed { get; set; } = null!;
        public int Age { get; set; }
        public string HealthStatus { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public int? LitterSize { get; set; }
        public string? ImagePath { get; set; }   




        public string UserId { get; set; }= null!;
        public virtual User? User { get; set; }
    }
}
