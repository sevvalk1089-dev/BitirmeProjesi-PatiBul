using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PatiBul.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatiBul.Data.Context
{
    public class PatiBulDbContext: IdentityDbContext<User>
    {
        public PatiBulDbContext(DbContextOptions<PatiBulDbContext> options) : base(options)
        {
        }
        public DbSet<Dog> Dogs { get; set; } = null!;
        public DbSet<Message> Messages { get; set; } = null!;
        public DbSet<Favorite> Favorites { get; set; } = null!;


    }
}
