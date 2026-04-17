using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatiBul.Entity.Entities
{
    public class User:IdentityUser
    {
        public string FullName { get; set; } = null!;
        public string City { get; set; } = null!;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public ICollection<Dog> Dogs { get; set; } = new List<Dog>();

    }
}
