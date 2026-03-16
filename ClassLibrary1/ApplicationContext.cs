using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ClassLibrary1
{
    public class ApplicationContext : DbContext
    {
        public DbSet<PartnerType> PartnerTypes { get; set; } = null;
        public DbSet<Partner> Partners { get; set; } = null;
        public DbSet<Product> Products { get; set; } = null;
        public DbSet<PartnerProduct> PartnerProducts { get; set; } = null;

        public ApplicationContext()
        {
            //Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=bakanov;Username=app;Password=123456789");
        }
    }
}
